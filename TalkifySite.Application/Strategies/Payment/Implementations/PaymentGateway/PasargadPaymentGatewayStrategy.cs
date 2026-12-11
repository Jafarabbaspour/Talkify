using System.Net.Http.Headers;
using TalkifySite.Application.DTOs.Pasargad;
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

public class PasargadPaymentGatewayStrategy : IPaymentGatewayStrategy
{
    private const int SuccessResultCode = 0;
    private const int PaidInquiryStatus = 2;
    private const int PurchaseServiceCode = 8;

    private readonly IPaymentGatewayService _paymentGatewayService;
    private readonly HttpClient _httpClient;
    private readonly IPaymentRequestService _paymentRequestService;
    private readonly IPaymentRequestRepository _paymentRequestRepository;
    private readonly ResiliencePipeline _startPayResiliencePipeline;
    private readonly ResiliencePipeline _verifyResiliencePipeline;

    public PasargadPaymentGatewayStrategy(IPaymentGatewayService paymentGatewayService, IHttpClientFactory httpClientFactory,
        ResiliencePipelineProvider<string> pipelineProvider, IPaymentRequestService paymentRequestService,
        IPaymentRequestRepository paymentRequestRepository)
    {
        _paymentGatewayService = paymentGatewayService;
        _paymentRequestService = paymentRequestService;
        _paymentRequestRepository = paymentRequestRepository;
        _httpClient = httpClientFactory.CreateClient(nameof(PasargadPaymentGatewayStrategy));
        _startPayResiliencePipeline = pipelineProvider.GetPipeline(ResiliencePipeLine.StartPayPipeline);
        _verifyResiliencePipeline = pipelineProvider.GetPipeline(ResiliencePipeLine.VerifyPipeline);
    }

    public async Task<Result<PaymentRequestViewModel>> StartPay(StartPayViewModel paymentModel)
    {
        var gateway =
            await _paymentGatewayService.GetPaymentGatewayByTypeAsync(paymentModel.PaymentRequest.GatewayType);

        if (!IsConfigured(gateway))
            return Result.Failure<PaymentRequestViewModel>(ErrorMessages.PaymentGatewayNotFound);

        var invoice = Guid.NewGuid().ToString();

        var user = paymentModel.UserDetails;

        PasargadPurchaseRequestDto requestDto = new()
        {
            Amount = (long)paymentModel.PaymentRequest.Price.ConvertToRial(),
            CallBackApi = paymentModel.PaymentRequest.CallbackUrl,
            Description = paymentModel.PaymentRequest.Type.GetEnumName(),
            Invoice = invoice,
            InvoiceDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture),
            MobileNumber = user?.Mobile ?? "",
            PayerName = user != null ? $"{user.FirstName} {user.LastName}".Trim() : "",
            ServiceCode = PurchaseServiceCode,
            ServiceType = "PURCHASE",
            TerminalNumber = gateway!.TerminalId!,
        };

        try
        {
            if (!await TryAuthorizeAsync())
                return Result.Failure<PaymentRequestViewModel>(ErrorMessages.OperationFailedError);

            var response = await _startPayResiliencePipeline.ExecuteAsync(async token =>
                await _httpClient.PostAsync<PasargadPurchaseResponseDto>(PasargadStatics.PurchaseUrl, requestDto, token));

            if (!response.IsSuccess ||
                response.Result is not { ResultCode: SuccessResultCode, Data: { } data } ||
                string.IsNullOrWhiteSpace(data.Url) ||
                string.IsNullOrWhiteSpace(data.UrlId))
            {
                return Result.Failure<PaymentRequestViewModel>(
                    response.Result?.ResultMsg ?? ErrorMessages.OperationFailedError);
            }

            var paymentRequest = await _paymentRequestRepository.GetByIdAsync(paymentModel.PaymentRequest.Id);
            if (paymentRequest == null)
                return Result.Failure<PaymentRequestViewModel>(ErrorMessages.PaymentDiscrepancyOfInformationError);

            paymentRequest.PaymentToken = invoice;
            // not AdditionalData: that one holds the order data
            paymentRequest.GatewayRequestPaymentResult = data.UrlId;
            await _paymentRequestRepository.SaveChangesAsync();

            return new PaymentRequestViewModel { TargetUrl = data.Url };
        }
        catch (Exception e) when (e is HttpRequestException or TimeoutRejectedException or TaskCanceledException or JsonException)
        {
            return Result.Failure<PaymentRequestViewModel>(ErrorMessages.OperationFailedError);
        }
    }

    public async Task<Result<VerifyPaymentViewModel>> VerifyPayment(PaymentCallbackViewModel callbackModel)
    {
        if (callbackModel == null)
            return Result.Failure<VerifyPaymentViewModel>(ErrorMessages.OperationFailedError);

        var gateway =
            await _paymentGatewayService.GetPaymentGatewayByTypeAsync(PaymentGatewayType.PasargadBank);

        if (!IsConfigured(gateway))
            return Result.Failure<VerifyPaymentViewModel>(ErrorMessages.PaymentGatewayNotFound);

        var internalVerifyResult = await _paymentRequestService.VerifyInternal(callbackModel);
        if (internalVerifyResult.IsFailure)
            return Result.Failure<VerifyPaymentViewModel>(internalVerifyResult.Message!);

        var paymentRequest = internalVerifyResult.Value;

        if (string.IsNullOrWhiteSpace(paymentRequest.PaymentToken) ||
            string.IsNullOrWhiteSpace(paymentRequest.GatewayRequestPaymentResult))
            return Result.Failure<VerifyPaymentViewModel>(ErrorMessages.PaymentDiscrepancyOfInformationError);

        try
        {
            if (!await TryAuthorizeAsync())
                return Result.Failure<VerifyPaymentViewModel>(ErrorMessages.OperationFailedError);

            // nothing from the callback is trusted: the bank is asked about the invoice we saved in StartPay
            PasargadPaymentInquiryRequestDto inquiryDto = new() { InvoiceId = paymentRequest.PaymentToken };

            var inquiry = await _verifyResiliencePipeline.ExecuteAsync(async token =>
                await _httpClient.PostAsync<PasargadPaymentInquiryResponseDto>(
                    PasargadStatics.InquiryRequest, inquiryDto, token));

            if (!inquiry.IsSuccess ||
                inquiry.Result is not { ResultCode: SuccessResultCode, Data: { Status: PaidInquiryStatus } paid } ||
                paid.Amount != (long)callbackModel.Price ||
                paid.Invoice != paymentRequest.PaymentToken)
            {
                return Result.Failure<VerifyPaymentViewModel>(ErrorMessages.PaymentDiscrepancyOfInformationError);
            }

            PasargadConfirmTransactionRequestDto confirmDto = new()
            {
                Invoice = paymentRequest.PaymentToken,
                UrlId = paymentRequest.GatewayRequestPaymentResult
            };

            var confirm = await _verifyResiliencePipeline.ExecuteAsync(async token =>
                await _httpClient.PostAsync<PasargadConfirmTransactionResponseDto>(
                    PasargadStatics.ConfirmTransaction, confirmDto, token));

            if (!confirm.IsSuccess || confirm.Result is not { ResultCode: SuccessResultCode })
            {
                return Result.Failure<VerifyPaymentViewModel>(
                    confirm.Result?.ResultMsg ?? ErrorMessages.PaymentCallbackError);
            }

            return new VerifyPaymentViewModel
            {
                RefId = confirm.Result.Data?.TrackId ?? paymentRequest.PaymentToken,
                CardPan = confirm.Result.Data?.MaskedCardNumber,
                Price = paymentRequest.Price,
                PaymentRequestId = callbackModel.PaymentId,
                RequestType = paymentRequest.Type
            };
        }
        catch (Exception e) when (e is HttpRequestException or TimeoutRejectedException or TaskCanceledException or JsonException)
        {
            return Result.Failure<VerifyPaymentViewModel>(ErrorMessages.OperationFailedError);
        }
    }

    private static bool IsConfigured(TalkifySite.Domain.ViewModels.PaymentGateway.PaymentGatewayViewModel? gateway) =>
        gateway != null &&
        !string.IsNullOrWhiteSpace(gateway.TerminalId) &&
        !string.IsNullOrWhiteSpace(PasargadStatics.UserName) &&
        !string.IsNullOrWhiteSpace(PasargadStatics.Password);

    private async Task<bool> TryAuthorizeAsync()
    {
        PasargadGetTokenRequestDto tokenDto = new()
        {
            UserName = PasargadStatics.UserName,
            Password = PasargadStatics.Password
        };

        var response = await _startPayResiliencePipeline.ExecuteAsync(async token =>
            await _httpClient.PostAsync<PasargadGetTokenResponseDto>(PasargadStatics.GetTokenUrl, tokenDto, token));

        if (!response.IsSuccess || string.IsNullOrWhiteSpace(response.Result?.Token))
            return false;

        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", response.Result.Token);

        return true;
    }
}
