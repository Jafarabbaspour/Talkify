using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;
using TalkifySite.Web.Extensions;
using AsyncKeyedLock;
using TalkifySite.Application.DTOs.Payment;
using TalkifySite.Application.Extensions;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Application.Strategies.Payment.Interface;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.PaymentRequest;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TalkifySite.Web.Controllers;

public class PaymentController(
    IPaymentRequestService paymentRequestService,
    IUserService userService,
    AsyncKeyedLocker<Guid> locker,
    ILogger<PaymentController> logger) : BaseController
{
    #region Pay

    [Authorize]
    [HttpGet("/start-pay/{paymentRequestId:guid}")]
    [EnableRateLimiting(SecurityExtensions.Payment)]
    public async Task<IActionResult> StartPay(Guid paymentRequestId)
    {
        using (await locker.LockAsync(paymentRequestId))
        {
            var startPayValidationsResult =
                await StartPayValidations(paymentRequestId);

            if (startPayValidationsResult.IsFailure)
                return ErrorPayment(new ErrorPaymentViewModel
                {
                    Message = startPayValidationsResult.Message!
                });

            var requestPaymentResult = await TryStartPayAsync(startPayValidationsResult.Value);

            if (requestPaymentResult.IsFailure)
                return ErrorPayment(new ErrorPaymentViewModel
                {
                    Message = requestPaymentResult.Message!
                });

            return Redirect(requestPaymentResult.Value.TargetUrl);
        }
    }

    #endregion

    /// <summary>A plan bought from the wallet ends on the same page as a bank payment.</summary>
    [Route("/payment/wallet-success")]
    public IActionResult WalletSuccess() => TempData["WalletPurchase"] is null
        ? Redirect("/")
        : SuccessPayment(new SuccessPaymentViewModel { Price = "", Type = Domain.Enums.Payment.PaymentRequestType.Order });

    #region Callback

    [Route("/payment/{provider}/callback/{paymentId:guid}", Name = nameof(PaymentCallback))]
    public async Task<IActionResult> PaymentCallback(
        string provider,
        Guid paymentId)
    {
        using (await locker.LockAsync(paymentId))
        {
            var requestPaymentResult = await paymentRequestService.GetByIdAsync(paymentId);

            if (requestPaymentResult.IsFailure)
                return ErrorPayment(new ErrorPaymentViewModel
                {
                    Message = ErrorMessages.PaymentCallbackError
                });

            if (!string.Equals(
                    provider,
                    requestPaymentResult.Value.GatewayType.ToString(),
                    StringComparison.OrdinalIgnoreCase))
            {
                return ErrorPayment(new ErrorPaymentViewModel
                {
                    Message = ErrorMessages.PaymentDiscrepancyOfInformationError
                });
            }

            // the bank address opened again (reload, back button, second tap): report what already happened
            var done = requestPaymentResult.Value;
            if (done.IsProcessed)
                return done.Type != Domain.Enums.Payment.PaymentRequestType.Wallet && done.OrderId is null
                    ? ErrorPayment(new ErrorPaymentViewModel
                    {
                        Message = done.Type == Domain.Enums.Payment.PaymentRequestType.OfficialInvoice
                            ? ErrorMessages.OfficialInvoiceFailedMoneyInWallet : ErrorMessages.OrderFailedMoneyInWallet,
                        Type = done.Type
                    })
                    : SuccessPayment(new SuccessPaymentViewModel
                    {
                        GatewayRefId = done.RefId,
                        PaymentRefId = done.Id.ToString(),
                        Price = done.Price.ToString("#,##0"),
                        Type = done.Type,
                    });

            var gatewayStrategy =
                HttpContext.RequestServices.GetRequiredKeyedService<IPaymentGatewayStrategy>(provider);

            Request.EnableBuffering();

            using var reader = new StreamReader(
                Request.Body,
                leaveOpen: true);

            var body = await reader.ReadToEndAsync();

            Request.Body.Position = 0;
            var form = Request.HasFormContentType
                ? await Request.ReadFormAsync()
                : null;

            var callback = new PaymentCallbackViewModel
            {
                Body = body,
                Headers = Request.Headers,
                Query = Request.Query,
                Form = form,
                PaymentId = paymentId,
                Price = requestPaymentResult.Value.Price.ConvertToRial(),
            };

            var result = await gatewayStrategy.VerifyPayment(callback);

            if (result.IsFailure)
            {
                logger.LogWarning("SecurityEvent {SecurityEvent}: {Provider} payment {PaymentRequestId}",
                    "PaymentVerificationFailed", provider, paymentId);

                return ErrorPayment(new ErrorPaymentViewModel()
                {
                    Message = result.Message!,
                    Type = done.Type
                });
            }

            var finalizePaymentStrategy =
                HttpContext.RequestServices.GetRequiredKeyedService<IFinalizePaymentStrategy>(result.Value.RequestType
                    .ToString().ToLowerInvariant());

            var finalizePaymentResult = await finalizePaymentStrategy.FinalizePaymentAsync(result.Value);

            if (finalizePaymentResult.IsFailure)
            {
                // the gateway verified this payment: someone must compare it with the wallet
                logger.LogError("SecurityEvent {SecurityEvent}: {Provider} payment {PaymentRequestId}, bank ref {RefId}",
                    "PaymentVerifiedButNotCompleted", provider, paymentId, result.Value.RefId);

                return ErrorPayment(new ErrorPaymentViewModel
                {
                    Message = finalizePaymentResult.Message!,
                    Type = result.Value.RequestType
                });
            }


            return SuccessPayment(new SuccessPaymentViewModel
            {
                CardPan = result.Value.CardPan,
                GatewayRefId = result.Value.RefId,
                PaymentRefId = result.Value.PaymentRequestId.ToString(),
                Price = result.Value.Price.ToString("#,##0"),
                Type = result.Value.RequestType,
            });
        }
    }

    #endregion

    #region Tools

    // a gateway that crashes must count as a failed one, so the backup still gets its turn
    private async Task<Result<PaymentRequestViewModel>> TryStartPayAsync(StartPayViewModel model)
    {
        var gatewayType = model.PaymentRequest.GatewayType.ToString();

        try
        {
            return await HttpContext.RequestServices
                .GetRequiredKeyedService<IPaymentGatewayStrategy>(gatewayType)
                .StartPay(model);
        }
        catch (Exception e)
        {
            logger.LogError(e, "{Provider} could not start payment {PaymentRequestId}",
                gatewayType, model.PaymentRequest.Id);

            return Result.Failure<PaymentRequestViewModel>(ErrorMessages.OperationFailedError);
        }
    }

    #region Request pay validations

    private async Task<Result<StartPayViewModel>> StartPayValidations(
        Guid paymentRequestId)
    {
        var requestPaymentResult =
            await paymentRequestService.GetByIdAsync(paymentRequestId);

        if (requestPaymentResult.IsFailure)
            return Result.Failure<StartPayViewModel>(
                ErrorMessages.RequestPaymentNotFoundError);

        var requestPayment = requestPaymentResult.Value;

        // only the person who opened the payment may start it
        if (requestPayment.UserId != User.GetUserId())
            return Result.Failure<StartPayViewModel>(ErrorMessages.PaymentCallbackError);

        // بررسی اعتبار درخواست پرداخت
        var validationResult = await paymentRequestService.ValidateForPayAsync(
            new ValidatePaymentRequestViewModel
            {
                RequestPaymentId = paymentRequestId
            });

        if (validationResult.IsFailure)
            return Result.Failure<StartPayViewModel>(
                validationResult.Message ??
                ErrorMessages.RequestPaymentNotFoundError);

        requestPayment.CallbackUrl = Url.RouteUrl(
            nameof(PaymentCallback),
            new
            {
                provider = requestPayment.GatewayType.ToString(),
                paymentId = paymentRequestId
            },
            protocol: Request.Scheme)!;

        var userDetailsResult = await userService.GetByIdAsync(requestPayment.UserId ?? 0);
        if (userDetailsResult.IsFailure)
            return Result.Failure<StartPayViewModel>(userDetailsResult.Message ?? ErrorMessages.UserNotFoundError);

        return Result.Success(new StartPayViewModel
        {
            PaymentRequest = requestPayment,
            UserDetails = userDetailsResult.Value
        });
    }

    #endregion

    #region Final result actions

    public IActionResult ErrorPayment(ErrorPaymentViewModel model) => View("ErrorPayment", model);

    public IActionResult SuccessPayment(SuccessPaymentViewModel model) => View("SuccessPayment", model);

    #endregion

    #endregion
}