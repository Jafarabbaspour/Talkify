using TalkifySite.Application.DTOs.ZarrinPal;
using TalkifySite.Application.Extensions;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Application.Statics;
using TalkifySite.Application.Strategies.Payment.Interface;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Enums.Payment;
using TalkifySite.Domain.Enums.PaymentGateway;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.PaymentRequest;
using Newtonsoft.Json;
using Polly;
using Polly.Registry;
using Polly.Timeout;

namespace TalkifySite.Application.Strategies.Payment.Implementations.PaymentGateway;

public class ZarinPalPaymentGatewayStrategy : IPaymentGatewayStrategy
{
    private readonly IPaymentGatewayService _paymentGatewayService;
    private readonly HttpClient _httpClient;
    private readonly string _startPayUrl;
    private readonly string _verifyUrl;
    private readonly IPaymentRequestService _paymentRequestService;
    private readonly IPaymentRequestRepository _paymentRequestRepository;
    private readonly ResiliencePipeline _startPayResiliencePipeline;
    private readonly ResiliencePipeline _verifyResiliencePipeline;


    public ZarinPalPaymentGatewayStrategy(IPaymentGatewayService paymentGatewayService, IHttpClientFactory httpClientFactory,
        ResiliencePipelineProvider<string> pipelineProvider, IPaymentRequestService paymentRequestService,
        IPaymentRequestRepository paymentRequestRepository)
    {
        _paymentGatewayService = paymentGatewayService;
        _paymentRequestService = paymentRequestService;
        _paymentRequestRepository = paymentRequestRepository;
        _startPayUrl = "v4/payment/request.json";
        _verifyUrl = "v4/payment/verify.json";
        _httpClient = httpClientFactory.CreateClient(nameof(ZarinPalPaymentGatewayStrategy));
        #if DEBUG
        _httpClient.BaseAddress = new("https://sandbox.zarinpal.com/pg/");
        #else
        _httpClient.BaseAddress = new("https://payment.zarinpal.com/pg/");
        #endif
        _startPayResiliencePipeline = pipelineProvider.GetPipeline(ResiliencePipeLine.StartPayPipeline);
        _verifyResiliencePipeline = pipelineProvider.GetPipeline(ResiliencePipeLine.VerifyPipeline);
    }

    public async Task<Result<PaymentRequestViewModel>> StartPay(StartPayViewModel paymentModel)
    {
        var gateway =
            await _paymentGatewayService.GetPaymentGatewayByTypeAsync(paymentModel.PaymentRequest.GatewayType);

        if (gateway == null || string.IsNullOrWhiteSpace(gateway.MerchantId))
            return Result.Failure<PaymentRequestViewModel>(ErrorMessages.PaymentGatewayNotFound);

        ZarinPalPaymentRequestDto requestDto = new()
        {
            MerchantId = gateway.MerchantId,
            Amount = (long)paymentModel.PaymentRequest.Price.ConvertToRial(),
            Currency = "IRR",
            Description = paymentModel.PaymentRequest.Type.GetEnumName(),
            CallBackUrl = paymentModel.PaymentRequest.CallbackUrl,
        };

        try
        {
            var response = await _startPayResiliencePipeline.ExecuteAsync(async token =>
                await _httpClient.PostAsync<ZarinPalPaymentResponseDto>(_startPayUrl, requestDto, token));

            var data = response.Result?.Data;

            if (!response.IsSuccess || data is not { Code: ZarinPalStatusCode.Success } ||
                string.IsNullOrWhiteSpace(data.Authority))
            {
                return Result.Failure<PaymentRequestViewModel>(
                    ZarinPalStatusMessages.GetMessage(response.Result?.Errors?.Code ?? data?.Code) ??
                    ErrorMessages.OperationFailedError);
            }

            var paymentRequest = await _paymentRequestRepository.GetByIdAsync(paymentModel.PaymentRequest.Id);
            if (paymentRequest == null)
                return Result.Failure<PaymentRequestViewModel>(ErrorMessages.PaymentDiscrepancyOfInformationError);

            // binds this authority to this payment request, checked again in VerifyPayment
            paymentRequest.PaymentToken = data.Authority;
            await _paymentRequestRepository.SaveChangesAsync();

            return new PaymentRequestViewModel
            {
                // same host as the API (sandbox in DEBUG, live in Release)
                TargetUrl = new Uri(_httpClient.BaseAddress!, "StartPay/" + Uri.EscapeDataString(data.Authority)).ToString(),
            };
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
            await _paymentGatewayService.GetPaymentGatewayByTypeAsync(PaymentGatewayType.Zarinpal);

        if (gateway == null || string.IsNullOrWhiteSpace(gateway.MerchantId))
            return Result.Failure<VerifyPaymentViewModel>(ErrorMessages.PaymentGatewayNotFound);

        var internalVerifyResult = await _paymentRequestService.VerifyInternal(callbackModel);
        if (internalVerifyResult.IsFailure)
            return Result.Failure<VerifyPaymentViewModel>(internalVerifyResult.Message!);

        var paymentRequest = internalVerifyResult.Value;
        var authority = callbackModel.Query["Authority"].ToString();
        var status = callbackModel.Query["Status"].ToString();

        if (!status.Equals("OK", StringComparison.OrdinalIgnoreCase))
            return Result.Failure<VerifyPaymentViewModel>(ErrorMessages.PaymentCallbackError);

        if (string.IsNullOrWhiteSpace(authority) || authority != paymentRequest.PaymentToken)
            return Result.Failure<VerifyPaymentViewModel>(ErrorMessages.PaymentDiscrepancyOfInformationError);

        ZarinPalVerifyRequestDto request = new()
        {
            MerchantId = gateway.MerchantId,
            Amount = (long)callbackModel.Price,
            Authority = authority,
        };

        try
        {
            var response = await _verifyResiliencePipeline.ExecuteAsync(async token =>
                await _httpClient.PostAsync<ZarinPalVerifyResponseDto>(_verifyUrl, request, token));

            var data = response.Result?.Data;

            // AlreadyVerified is safe only because the authority is bound to this unpaid request above
            if (!response.IsSuccess ||
                data is not { Code: ZarinPalStatusCode.Success or ZarinPalStatusCode.AlreadyVerified })
            {
                return Result.Failure<VerifyPaymentViewModel>(
                    ZarinPalStatusMessages.GetMessage(response.Result?.Errors?.Code ?? data?.Code) ??
                    ErrorMessages.PaymentCallbackError);
            }

            return new VerifyPaymentViewModel
            {
                RefId = data.RefId.ToString(),
                CardPan = data.CardPan,
                Price = paymentRequest.Price,
                PaymentRequestId = callbackModel.PaymentId,
                RequestType = paymentRequest.Type,
            };
        }
        catch (Exception e) when (e is HttpRequestException or TimeoutRejectedException or TaskCanceledException or JsonException)
        {
            return Result.Failure<VerifyPaymentViewModel>(ErrorMessages.OperationFailedError);
        }
    }
}
