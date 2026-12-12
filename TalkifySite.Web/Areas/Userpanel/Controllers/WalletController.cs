using TalkifySite.Web.Extensions;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.ViewModels.Wallet;

namespace TalkifySite.Web.Areas.Userpanel.Controllers;

[AutoValidateAntiforgeryToken]
public class WalletController(IWalletService wallet, IPaymentGatewayService gateways) : UserpanelBaseController
{
    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public async Task<IActionResult> Index(ClientFilterWalletTransactionsViewModel filter)
    {
        filter.UserId = UserId;
        var result = await wallet.FilterAsync(filter);
        ViewBag.Balance = await wallet.GetBalanceAsync(UserId);
        ViewBag.Gateways = await gateways.GetActiveGatewaysAsync();
        return View(result.IsSuccess ? result.Value : filter);
    }

    [HttpPost]
    [EnableRateLimiting(SecurityExtensions.Payment)]
    public async Task<IActionResult> Charge(CreateWalletDepositViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ShowToasterErrorMessage(ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault() ?? "اطلاعات نامعتبر است.");
            return RedirectToAction(nameof(Index));
        }

        // never trust the user id of the form
        model.UserId = UserId;
        model.UserIP = HttpContext.Connection.RemoteIpAddress?.ToString();
        model.UserOS = Request.Headers.UserAgent.ToString();

        var request = await wallet.CreateDepositRequestAsync(model);
        if (request.IsFailure)
        {
            ShowToasterErrorMessage(request.Message);
            return RedirectToAction(nameof(Index));
        }
        return Redirect($"/start-pay/{request.Value.PaymentRequestId}");
    }
}
