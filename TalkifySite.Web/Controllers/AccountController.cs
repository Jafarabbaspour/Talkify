using TalkifySite.Domain.Enums.Captcha;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Client.User;
using TalkifySite.Web.Extensions;

namespace TalkifySite.Web.Controllers;

public class AccountController(IUserService userService, ILogger<AccountController> logger, ICaptchaService captchaService) : BaseController
{
    [HttpGet("register")]
    public IActionResult Register(string? returnUrl = null)
    {
        if (UserIsAuthenticated())
            return LocalRedirectOrHome(returnUrl);

        return View(new RegisterViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost("register")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting(SecurityExtensions.Register)]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (UserIsAuthenticated())
            return RedirectToAction("Index", "Home");

        if (!ModelState.IsValid)
        {
            ShowToasterErrorMessage(ErrorMessages.ModelNotValidError);
            return View(model);
        }

        // before the service: it sends an SMS or checks a password
        var captcha = await captchaService.VerifyAsync(CaptchaSection.Register, Request.Form);
        if (captcha.IsFailure)
        {
            ShowToasterErrorMessage(captcha.Message!);
            return View(model);
        }

        var result = await userService.RegisterAsync(model);
        if (result.IsFailure)
        {
            ShowToasterErrorMessage(result.Message ?? ErrorMessages.SomethingWentWrong);
            return View(model);
        }

        StoreOtpChallenge(result.Value);
        ShowToasterSuccessMessage(SuccessMessages.OtpSentSuccessfullyDone);
        return RedirectToAction(nameof(ConfirmOtpCode), new { returnUrl = model.ReturnUrl });
    }

    [HttpGet("login")]
    public IActionResult Login(string? returnUrl = null)
    {
        if (UserIsAuthenticated())
            return LocalRedirectOrHome(returnUrl);

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    // not sanitized: it would change a password holding characters such as < or &
    [HttpPost("login")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting(SecurityExtensions.Login)]
    public async Task<IActionResult> Login([IgnoreSanitize] LoginViewModel model)
    {
        if (UserIsAuthenticated())
            return RedirectToAction("Index", "Home");

        if (!ModelState.IsValid)
        {
            ShowToasterErrorMessage(ErrorMessages.ModelNotValidError);
            return View(model);
        }

        // before the service: it sends an SMS or checks a password
        var captcha = await captchaService.VerifyAsync(CaptchaSection.Login, Request.Form);
        if (captcha.IsFailure)
        {
            ShowToasterErrorMessage(captcha.Message!);
            return View(model);
        }

        if (model.UsePassword)
        {
            var passwordResult = await userService.LoginWithPasswordAsync(model);
            if (passwordResult.IsFailure)
            {
                LogSignInFailure("PasswordSignInFailed");
                ShowToasterErrorMessage(passwordResult.Message ?? ErrorMessages.SomethingWentWrong);
                return View(model);
            }

            return await CompleteLoginAsync(passwordResult.Value, model.ReturnUrl);
        }

        var result = await userService.LoginAsync(model);
        if (result.IsFailure)
        {
            ShowToasterErrorMessage(result.Message ?? ErrorMessages.SomethingWentWrong);
            return View(model);
        }

        StoreOtpChallenge(result.Value);
        ShowToasterSuccessMessage(SuccessMessages.OtpSentSuccessfullyDone);
        return RedirectToAction(nameof(ConfirmOtpCode), new { returnUrl = model.ReturnUrl });
    }

    [HttpGet("confirm-otp")]
    public async Task<IActionResult> ConfirmOtpCode(string? returnUrl)
    {
        if (UserIsAuthenticated())
            return RedirectToAction("Index", "Home");

        if (PeekOtpChallenge() is not { } challenge)
            return RedirectToAction(nameof(Login), new { returnUrl });

        ViewData["PhoneNumber"] = challenge.PhoneNumber;
        if (!await SetOtpSecondsRemainingAsync(challenge.UserId))
            return RedirectToAction(nameof(Login), new { returnUrl });

        return View(new OtpCodeViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost("confirm-otp")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting(SecurityExtensions.OtpVerify)]
    public async Task<IActionResult> ConfirmOtpCode(OtpCodeViewModel model)
    {
        if (UserIsAuthenticated())
            return RedirectToAction("Index", "Home");

        if (PeekOtpChallenge() is not { } challenge)
            return RedirectToAction(nameof(Login), new { returnUrl = model.ReturnUrl });

        ViewData["PhoneNumber"] = challenge.PhoneNumber;
        if (!ModelState.IsValid)
        {
            ShowToasterErrorMessage(ErrorMessages.InvalidConfirmationCode);
            await SetOtpSecondsRemainingAsync(challenge.UserId);
            return View(model);
        }

        var result = await userService.ConfirmOtpCodeAsync(challenge.UserId, model.Code);
        if (result.IsFailure)
        {
            LogSignInFailure("OneTimeCodeRejected");
            ShowToasterErrorMessage(result.Message ?? ErrorMessages.SomethingWentWrong);
            await SetOtpSecondsRemainingAsync(challenge.UserId);
            return View(model);
        }

        return await CompleteLoginAsync(result.Value, model.ReturnUrl);
    }

    [HttpPost("resend-otp")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting(SecurityExtensions.OtpSend)]
    public async Task<IActionResult> ResendOtpCode(string? returnUrl)
    {
        if (PeekOtpChallenge() is not { } challenge)
            return RedirectToAction(nameof(Login));

        var result = await userService.ResendOtpCodeSmsAsync(challenge.UserId);
        if (result.IsFailure)
            ShowToasterErrorMessage(result.Message ?? ErrorMessages.SomethingWentWrong);
        else
            ShowToasterSuccessMessage(SuccessMessages.OtpSentSuccessfullyDone);

        return RedirectToAction(nameof(ConfirmOtpCode), new { returnUrl });
    }

    [HttpGet("/account/access-denied")]
    public IActionResult AccessDenied() =>
        new ContentResult { StatusCode = StatusCodes.Status403Forbidden, ContentType = "text/plain; charset=utf-8", Content = "شما به این بخش دسترسی ندارید." };

    [HttpGet("/logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        ShowToasterSuccessMessage("با موفقیت از حساب خارج شدید.");
        return RedirectToAction("Index", "Home");
    }

    private bool UserIsAuthenticated() => User.Identity?.IsAuthenticated ?? false;

    // TempData is an encrypted cookie: the visitor can neither read nor change it
    private void StoreOtpChallenge(AccountOtpChallengeViewModel challenge)
    {
        TempData["UserId"] = challenge.UserId;
        TempData["Mobile"] = challenge.PhoneNumber;
    }

    private (int UserId, string PhoneNumber)? PeekOtpChallenge()
    {
        var userId = PeekTempData("UserId") as int? ?? 0;
        var phoneNumber = PeekTempData("Mobile") as string;
        return userId > 0 && !string.IsNullOrWhiteSpace(phoneNumber)
            ? (userId, phoneNumber)
            : null;
    }

    private async Task<bool> SetOtpSecondsRemainingAsync(int userId)
    {
        var result = await userService.GetActiveCodeExpireTimeAsync(userId);
        if (result.IsFailure)
        {
            ShowToasterErrorMessage(result.Message ?? ErrorMessages.ExpireConfirmCodeError);
            return false;
        }

        ViewData["OtpSecondsRemaining"] = Math.Max(0, (int)Math.Ceiling((result.Value - DateTime.Now).TotalSeconds));
        return true;
    }

    // never the mobile number, password or code: only where it came from
    private void LogSignInFailure(string securityEvent) =>
        logger.LogWarning("SecurityEvent {SecurityEvent} by {Client}", securityEvent,
            SecurityExtensions.ClientKey(HttpContext));

    private async Task<IActionResult> CompleteLoginAsync(AuthenticateUserViewModel user, string? returnUrl)
    {
        RemoveTempData("Mobile");
        RemoveTempData("UserId");

        await HttpContext.SignInUserAsync(user);
        ShowToasterSuccessMessage(SuccessMessages.WelcomeSuccessMessage);

        return LocalRedirectOrHome(returnUrl);
    }

    // only a path on this site: anything else would let a link send a fresh login somewhere else
    private IActionResult LocalRedirectOrHome(string? returnUrl) =>
        !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)
            ? LocalRedirect(returnUrl)
            : RedirectToAction("Index", "Home", new { area = "" });
}
