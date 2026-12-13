using AngleSharp.Common;
using TalkifySite.Application.DTOs;
using TalkifySite.Application.DTOs.NovinoPay;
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

public class NovinoPayGatewayStrategy : IPaymentGatewayStrategy
{
    private readonly IPaymentGatewayService _paymentGatewayService;
    private readonly HttpClient _httpClient;
    private readonly string _startPayUrl;
    private readonly string _verifyUrl;
    private readonly ResiliencePipeline _startPayResiliencePipeline;
    private readonly ResiliencePipeline _verifyResiliencePipeline;
    private readonly IPaymentRequestService _paymentRequestService;
    private readonly IPaymentRequestRepository _paymentRequestRepository;


    public NovinoPayGatewayStrategy(IPaymentGatewayService paymentGatewayService, IHttpClientFactory httpClientFactory,
          ResiliencePipelineProvider<string> pipelineProvider, IPaymentRequestService paymentRequestService,
          IPaymentRequestRepository paymentRequestRepository)
    {
        _paymentGatewayService = paymentGatewayService;
        _paymentRequestService = paymentRequestService;
        _paymentRequestRepository = paymentRequestRepository;

        _startPayUrl = "request";
        _verifyUrl = "verification";
        _httpClient = httpClientFactory.CreateClient(nameof(NovinoPayGatewayStrategy));
        // _httpClient.BaseAddress = new("https://api.novinopay.com/payment/ipg/v2/");
        _startPayResiliencePipeline = pipelineProvider.GetPipeline(ResiliencePipeLine.StartPayPipeline);
        _verifyResiliencePipeline = pipelineProvider.GetPipeline(ResiliencePipeLine.VerifyPipeline);
    }

    
    
    public async Task<Result<PaymentRequestViewModel>> StartPay(StartPayViewModel paymentModel)
    {
        var gateway =
            await _paymentGatewayService.GetPaymentGatewayByTypeAsync(
                paymentModel.PaymentRequest.GatewayType);

        if (gateway == null || string.IsNullOrEmpty(gateway.MerchantId))
            return Result.Failure<PaymentRequestViewModel>(
                ErrorMessages.PaymentGatewayNotFound);

        // the amount field is an int: above this the cast below would overflow
        if (paymentModel.PaymentRequest.Price.ConvertToRial() > int.MaxValue)
            return Result.Failure<PaymentRequestViewModel>(ErrorMessages.AmountTooLargeForGatewayError);

        NovinoStartPayRequest requestDto = new()
        {
            MerchantId = gateway.MerchantId,
            Amount = (long)paymentModel.PaymentRequest.Price.ConvertToRial(),
            CallbackUrl = paymentModel.PaymentRequest.CallbackUrl,
        };

        try
        {
            var response = await _startPayResiliencePipeline.ExecuteAsync(
                async token => await _httpClient.PostAsync<NovinoStartPayResponse>(
                    _startPayUrl, requestDto, token));

            if (!response.IsSuccess ||
                response.Result?.Data == null ||
                response.Result.Status != NovinoStatus.Success ||
                string.IsNullOrWhiteSpace(response.Result.Data.Authority))
            {
                return Result.Failure<PaymentRequestViewModel>(
                    response.Result?.Message ??
                    response.Result?.Status.GetMessage() ??
                    ErrorMessages.OperationFailedError);
            }

            var paymentRequest = await _paymentRequestRepository.GetByIdAsync(paymentModel.PaymentRequest.Id);
            if (paymentRequest == null)
                return Result.Failure<PaymentRequestViewModel>(ErrorMessages.PaymentDiscrepancyOfInformationError);

            // binds this authority to this payment request, checked again in VerifyPayment
            paymentRequest.PaymentToken = response.Result.Data.Authority;
            await _paymentRequestRepository.SaveChangesAsync();

            return new PaymentRequestViewModel
            {
                TargetUrl = response.Result.Data.PaymentUrl
            };
        }
        catch (HttpRequestException)
        {
            return Result.Failure<PaymentRequestViewModel>(
                ErrorMessages.OperationFailedError);
        }
        catch (Exception e) when (e is TimeoutRejectedException or TaskCanceledException or JsonException)
        {
            return Result.Failure<PaymentRequestViewModel>(
                ErrorMessages.OperationFailedError);
        }
    }

    public async Task<Result<VerifyPaymentViewModel>> VerifyPayment(PaymentCallbackViewModel callbackModel)
    {
         if (callbackModel == null)
            return Result.Failure<VerifyPaymentViewModel>(ErrorMessages.OperationFailedError);

         var gateway =
             await _paymentGatewayService.GetPaymentGatewayByTypeAsync(PaymentGatewayType.Novino);

         if (gateway == null)
             return Result.Failure<VerifyPaymentViewModel>(ErrorMessages.PaymentGatewayNotFound);

         if (string.IsNullOrEmpty(gateway.MerchantId))
             return Result.Failure<VerifyPaymentViewModel>(ErrorMessages.PaymentGatewayNotFound);

         var internalVerifyResult = await _paymentRequestService.VerifyInternal(callbackModel);
         if(internalVerifyResult.IsFailure)
             return Result.Failure<VerifyPaymentViewModel>(internalVerifyResult.Message!);

         try
         {
             string authority = callbackModel.Query.Single(s => s.Key == "Authority").Value.ToString();
             string status = callbackModel.Query.Single(s => s.Key == "PaymentStatus").Value.ToString();
             if (status.Equals("OK", StringComparison.InvariantCultureIgnoreCase))
             {
                 // AlreadyVerified below is safe only because of this check: one authority settles one request
                 if (authority != internalVerifyResult.Value.PaymentToken)
                     return Result.Failure<VerifyPaymentViewModel>(
                         ErrorMessages.PaymentDiscrepancyOfInformationError);

                 NovinoVerifyRequest request = new()
                 {
                     MerchantId = gateway.MerchantId,
                     Amount = (long)callbackModel.Price,
                     Authority = authority,
                 };

                 var response = await _verifyResiliencePipeline.ExecuteAsync(async token =>
                     await _httpClient.PostAsync<NovinoVerifyResponse>(_verifyUrl, request, token));


                 if (response is
                     {
                         IsSuccess: true,
                         Result:
                         {
                             Status: NovinoStatus.Success or NovinoStatus.AlreadyVerified,
                             Data: not null
                         }
                     })
                 {
                     var data = response.Result.Data;

                     if (data.Amount != (long)callbackModel.Price ||
                         data.Authority != authority ||
                         string.IsNullOrWhiteSpace(data.ReferenceId))
                     {
                         return Result.Failure<VerifyPaymentViewModel>(
                             ErrorMessages.PaymentDiscrepancyOfInformationError);
                     }

                     return new VerifyPaymentViewModel
                     {
                         RefId = data.ReferenceId,
                         CardPan = data.CardPan,
                         Price = internalVerifyResult.Value.Price,
                         PaymentRequestId = callbackModel.PaymentId,
                         RequestType = internalVerifyResult.Value.Type
                     };
                 }

                 return Result.Failure<VerifyPaymentViewModel>(response.Result?.Message ??
                                                               response.Result?.Status.GetMessage() ??
                                                               ErrorMessages.PaymentCallbackError);
             }

             return Result.Failure<VerifyPaymentViewModel>(ErrorMessages.PaymentCallbackError);
         }
         catch (ArgumentNullException)
         {
             return Result.Failure<VerifyPaymentViewModel>(ErrorMessages.OperationFailedError);
         }
         catch (InvalidOperationException)
         {
             return Result.Failure<VerifyPaymentViewModel>(ErrorMessages.OperationFailedError);
         }
         catch (HttpRequestException)
         {
             return Result.Failure<VerifyPaymentViewModel>(
                 "TEMPORARY_PAYMENT_VERIFICATION_ERROR");
         }
         catch (Exception e) when (e is TimeoutRejectedException or TaskCanceledException or JsonException)
         {
             return Result.Failure<VerifyPaymentViewModel>(
                 "TEMPORARY_PAYMENT_VERIFICATION_ERROR");
         }
    }
}