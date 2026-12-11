using System.Security.Cryptography;
using System.Text;
using TalkifySite.Application.DTOs.Melli;
using TalkifySite.Application.Extensions;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Application.Statics;
using TalkifySite.Application.Strategies.Payment.Interface;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Enums.PaymentGateway;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.PaymentRequest;
using Newtonsoft.Json;
using Polly;
using Polly.Registry;
using Polly.Timeout;

namespace TalkifySite.Application.Strategies.Payment.Implementations.PaymentGateway;

public class MelliPaymentGatewayStrategy : IPaymentGatewayStrategy
{
    private const string SuccessResCode = "0";

    private readonly IPaymentGatewayService _paymentGatewayService;
    private readonly HttpClient _httpClient;
    private readonly IPaymentRequestService _paymentRequestService;
    private readonly IPaymentRequestRepository _paymentRequestRepository;
    private readonly ResiliencePipeline _startPayResiliencePipeline;
    private readonly ResiliencePipeline _verifyResiliencePipeline;

    public MelliPaymentGatewayStrategy(IPaymentGatewayService paymentGatewayService, IHttpClientFactory httpClientFactory,
        ResiliencePipelineProvider<string> pipelineProvider, IPaymentRequestService paymentRequestService,
        IPaymentRequestRepository paymentRequestRepository)
    {
        _paymentGatewayService = paymentGatewayService;
        _paymentRequestService = paymentRequestService;
        _paymentRequestRepository = paymentRequestRepository;
        _httpClient = httpClientFactory.CreateClient(nameof(MelliPaymentGatewayStrategy));
        _startPayResiliencePipeline = pipelineProvider.GetPipeline(ResiliencePipeLine.StartPayPipeline);
        _verifyResiliencePipeline = pipelineProvider.GetPipeline(ResiliencePipeLine.VerifyPipeline);
    }

    public async Task<Result<PaymentRequestViewModel>> StartPay(StartPayViewModel paymentModel)
    {
        var gateway =
            await _paymentGatewayService.GetPaymentGatewayByTypeAsync(paymentModel.PaymentRequest.GatewayType);

        if (gateway == null ||
            string.IsNullOrWhiteSpace(gateway.MerchantId) ||
            string.IsNullOrWhiteSpace(gateway.TerminalId) ||
            string.IsNullOrWhiteSpace(MelliStatics.TerminalKey))
            return Result.Failure<PaymentRequestViewModel>(ErrorMessages.PaymentGatewayNotFound);

        var amount = (long)paymentModel.PaymentRequest.Price.ConvertToRial();

        // Sadad needs a unique numeric order id per attempt, and our payment request id is a Guid
        var orderId = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() * 1000 + RandomNumberGenerator.GetInt32(1000);

        try
        {
            MelliPaymentRequestDto requestDto = new()
            {
                TerminalId = gateway.TerminalId,
                MerchantId = gateway.MerchantId,
                Amount = amount,
                SignData = Sign($"{gateway.TerminalId};{orderId};{amount}"),
                ReturnUrl = paymentModel.PaymentRequest.CallbackUrl,
                LocalDateTime = DateTime.Now,
                OrderId = orderId
            };

            var response = await _startPayResiliencePipeline.ExecuteAsync(async token =>
                await _httpClient.PostAsync<MelliPaymentResponseDto>("api/v0/Request/PaymentRequest", requestDto, token));

            if (!response.IsSuccess ||
                response.Result is not { ResCode: SuccessResCode } ||
                string.IsNullOrWhiteSpace(response.Result.Token))
            {
                return Result.Failure<PaymentRequestViewModel>(
                    response.Result?.Description ?? ErrorMessages.OperationFailedError);
            }

            var paymentRequest = await _paymentRequestRepository.GetByIdAsync(paymentModel.PaymentRequest.Id);
            if (paymentRequest == null)
                return Result.Failure<PaymentRequestViewModel>(ErrorMessages.PaymentDiscrepancyOfInformationError);

            paymentRequest.PaymentToken = orderId.ToString();
            // not AdditionalData: that one holds the order data
            paymentRequest.GatewayRequestPaymentResult = response.Result.Token;
            await _paymentRequestRepository.SaveChangesAsync();

            return new PaymentRequestViewModel
            {
                TargetUrl = new Uri(_httpClient.BaseAddress!,
                    "Purchase/Index?token=" + Uri.EscapeDataString(response.Result.Token)).ToString()
            };
        }
        catch (Exception e) when (IsGatewayFailure(e))
        {
            return Result.Failure<PaymentRequestViewModel>(ErrorMessages.OperationFailedError);
        }
    }

    public async Task<Result<VerifyPaymentViewModel>> VerifyPayment(PaymentCallbackViewModel callbackModel)
    {
        if (callbackModel == null)
            return Result.Failure<VerifyPaymentViewModel>(ErrorMessages.OperationFailedError);

        var gateway =
            await _paymentGatewayService.GetPaymentGatewayByTypeAsync(PaymentGatewayType.MeliBank);

        if (gateway == null || string.IsNullOrWhiteSpace(MelliStatics.TerminalKey))
            return Result.Failure<VerifyPaymentViewModel>(ErrorMessages.PaymentGatewayNotFound);

        var internalVerifyResult = await _paymentRequestService.VerifyInternal(callbackModel);
        if (internalVerifyResult.IsFailure)
            return Result.Failure<VerifyPaymentViewModel>(internalVerifyResult.Message!);

        var paymentRequest = internalVerifyResult.Value;

        if (!callbackModel.TryGetValue("ResCode", out var resCode) || resCode != SuccessResCode)
            return Result.Failure<VerifyPaymentViewModel>(ErrorMessages.PaymentCallbackError);

        // the token must be the one issued for this request, or a cheap payment could settle an expensive one
        if (!callbackModel.TryGetValue("Token", out var bankToken) || bankToken != paymentRequest.GatewayRequestPaymentResult)
            return Result.Failure<VerifyPaymentViewModel>(ErrorMessages.PaymentDiscrepancyOfInformationError);

        try
        {
            MelliVerifyRequestDto requestDto = new()
            {
                Token = bankToken!,
                SignData = Sign(bankToken!)
            };

            var response = await _verifyResiliencePipeline.ExecuteAsync(async token =>
                await _httpClient.PostAsync<MelliVerifyResponseDto>("api/v0/Advice/Verify", requestDto, token));

            if (!response.IsSuccess || response.Result is not { ResCode: SuccessResCode })
            {
                return Result.Failure<VerifyPaymentViewModel>(
                    response.Result?.Description ?? ErrorMessages.PaymentCallbackError);
            }

            if (response.Result.Amount != (long)callbackModel.Price ||
                response.Result.OrderId != paymentRequest.PaymentToken ||
                string.IsNullOrWhiteSpace(response.Result.RetrivalRefNo))
            {
                return Result.Failure<VerifyPaymentViewModel>(ErrorMessages.PaymentDiscrepancyOfInformationError);
            }

            return new VerifyPaymentViewModel
            {
                RefId = response.Result.RetrivalRefNo,
                CardPan = null,
                Price = paymentRequest.Price,
                PaymentRequestId = callbackModel.PaymentId,
                RequestType = paymentRequest.Type
            };
        }
        catch (Exception e) when (IsGatewayFailure(e))
        {
            return Result.Failure<VerifyPaymentViewModel>(ErrorMessages.OperationFailedError);
        }
    }

    /// <summary>Sadad signature: 3DES (ECB, PKCS7) with the terminal key, Base64 in and out.</summary>
    private static string Sign(string text)
    {
        using var tripleDes = TripleDES.Create();
        tripleDes.Key = Convert.FromBase64String(MelliStatics.TerminalKey);

        return Convert.ToBase64String(tripleDes.EncryptEcb(Encoding.UTF8.GetBytes(text), PaddingMode.PKCS7));
    }

    // FormatException / CryptographicException: the configured terminal key is not a valid 3DES key
    private static bool IsGatewayFailure(Exception e) =>
        e is HttpRequestException or TimeoutRejectedException or TaskCanceledException or JsonException
            or FormatException or CryptographicException;
}
