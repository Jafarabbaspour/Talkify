using System.Globalization;
using TalkifySite.Application.DTOs.Zibal;
using TalkifySite.Application.Extensions;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Application.Statics;
using TalkifySite.Application.Strategies.Payment.Interface;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Enums.PaymentGateway;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.PaymentGateway;
using TalkifySite.Domain.ViewModels.PaymentRequest;
using Newtonsoft.Json;
using Polly;
using Polly.Registry;
using Polly.Timeout;

namespace TalkifySite.Application.Strategies.Payment.Implementations.PaymentGateway;

public class ZibalPaymentGatewayStrategy : IPaymentGatewayStrategy
{
    /// <summary>Zibal's public test merchant: every payment is fake.</summary>
    private const string SandboxMerchant = "zibal";

    private const int Success = 100;
    private const int AlreadyVerified = 201;

    private readonly IPaymentGatewayService _paymentGatewayService;
    private readonly HttpClient _httpClient;
    private readonly IPaymentRequestService _paymentRequestService;
    private readonly IPaymentRequestRepository _paymentRequestRepository;
    private readonly ResiliencePipeline _startPayResiliencePipeline;
    private readonly ResiliencePipeline _verifyResiliencePipeline;

    public ZibalPaymentGatewayStrategy(IPaymentGatewayService paymentGatewayService, IHttpClientFactory httpClientFactory,
        ResiliencePipelineProvider<string> pipelineProvider, IPaymentRequestService paymentRequestService,
        IPaymentRequestRepository paymentRequestRepository)
    {
        _paymentGatewayService = paymentGatewayService;
        _paymentRequestService = paymentRequestService;
        _paymentRequestRepository = paymentRequestRepository;
        _httpClient = httpClientFactory.CreateClient(nameof(ZibalPaymentGatewayStrategy));
        _startPayResiliencePipeline = pipelineProvider.GetPipeline(ResiliencePipeLine.StartPayPipeline);
        _verifyResiliencePipeline = pipelineProvider.GetPipeline(ResiliencePipeLine.VerifyPipeline);
    }

    public async Task<Result<PaymentRequestViewModel>> StartPay(StartPayViewModel paymentModel)
    {
        var gateway =
            await _paymentGatewayService.GetPaymentGatewayByTypeAsync(paymentModel.PaymentRequest.GatewayType);

        if (!IsConfigured(gateway))
            return Result.Failure<PaymentRequestViewModel>(ErrorMessages.PaymentGatewayNotFound);

        ZibalPaymentRequestDto requestDto = new()
        {
            Merchant = gateway!.MerchantId,
            Amount = (long)paymentModel.PaymentRequest.Price.ConvertToRial(),
            CallbackUrl = paymentModel.PaymentRequest.CallbackUrl,
            Description = paymentModel.PaymentRequest.Type.GetEnumName(),
            OrderId = paymentModel.PaymentRequest.Id.ToString(),
        };

        try
        {
            var response = await _startPayResiliencePipeline.ExecuteAsync(async token =>
                await _httpClient.PostAsync<ZibalPaymentResponseDto>("v1/request", requestDto, token));

            if (!response.IsSuccess || response.Result is not { Result: Success, TrackId: > 0 } data)
                return Result.Failure<PaymentRequestViewModel>(
                    response.Result?.Message ?? ErrorMessages.OperationFailedError);

            var paymentRequest = await _paymentRequestRepository.GetByIdAsync(paymentModel.PaymentRequest.Id);
            if (paymentRequest == null)
                return Result.Failure<PaymentRequestViewModel>(ErrorMessages.PaymentDiscrepancyOfInformationError);

            var trackId = data.TrackId.Value.ToString(CultureInfo.InvariantCulture);

            // binds this trackId to this payment request, checked again in VerifyPayment
            paymentRequest.PaymentToken = trackId;
            await _paymentRequestRepository.SaveChangesAsync();

            // Zibal needs the Referer header here; the browser sends it on our redirect
            return new PaymentRequestViewModel
            {
                TargetUrl = new Uri(_httpClient.BaseAddress!, "start/" + trackId).ToString(),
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
            await _paymentGatewayService.GetPaymentGatewayByTypeAsync(PaymentGatewayType.Zibal);

        if (!IsConfigured(gateway))
            return Result.Failure<VerifyPaymentViewModel>(ErrorMessages.PaymentGatewayNotFound);

        var internalVerifyResult = await _paymentRequestService.VerifyInternal(callbackModel);
        if (internalVerifyResult.IsFailure)
            return Result.Failure<VerifyPaymentViewModel>(internalVerifyResult.Message!);

        var paymentRequest = internalVerifyResult.Value;

        if (callbackModel.Query["success"] != "1")
            return Result.Failure<VerifyPaymentViewModel>(ErrorMessages.PaymentCallbackError);

        if (!long.TryParse(paymentRequest.PaymentToken, CultureInfo.InvariantCulture, out var trackId) ||
            callbackModel.Query["trackId"] != paymentRequest.PaymentToken)
            return Result.Failure<VerifyPaymentViewModel>(ErrorMessages.PaymentDiscrepancyOfInformationError);

        ZibalVerifyRequestDto request = new() { Merchant = gateway!.MerchantId, TrackId = trackId };

        try
        {
            var response = await _verifyResiliencePipeline.ExecuteAsync(async token =>
                await _httpClient.PostAsync<ZibalVerifyResponseDto>("v1/verify", request, token));

            var data = response.Result;

            // AlreadyVerified is safe only because the trackId is bound to this unpaid request above
            if (!response.IsSuccess || data is not { Result: Success or AlreadyVerified })
                return Result.Failure<VerifyPaymentViewModel>(data?.Message ?? ErrorMessages.PaymentCallbackError);

            if (data.Amount != (long)callbackModel.Price)
                return Result.Failure<VerifyPaymentViewModel>(ErrorMessages.PaymentDiscrepancyOfInformationError);

            return new VerifyPaymentViewModel
            {
                RefId = string.IsNullOrWhiteSpace(data.RefNumber) ? paymentRequest.PaymentToken! : data.RefNumber,
                CardPan = data.CardNumber,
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

    private static bool IsConfigured(PaymentGatewayViewModel? gateway)
    {
        if (string.IsNullOrWhiteSpace(gateway?.MerchantId))
            return false;

#if DEBUG
        return true;
#else
        // the test merchant on the live site would hand out wallet money for free
        return !gateway.MerchantId.Trim().Equals(SandboxMerchant, StringComparison.OrdinalIgnoreCase);
#endif
    }
}
