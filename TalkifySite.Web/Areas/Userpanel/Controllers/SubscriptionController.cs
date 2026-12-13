using TalkifySite.Web.Extensions;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.ViewModels.Order;

namespace TalkifySite.Web.Areas.Userpanel.Controllers;

[AutoValidateAntiforgeryToken]
public class SubscriptionController(ISubscriptionService subscription, IOrderService orders, IPaymentGatewayService gateways, IPlanService planService) : UserpanelBaseController
{
    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private string? Ip => HttpContext.Connection.RemoteIpAddress?.ToString();

    public async Task<IActionResult> Index() => View(await subscription.GetOverviewAsync(UserId));

    public async Task<IActionResult> Plans()
    {
        ViewData["CurrentItemIds"] = await subscription.GetCurrentItemIdsAsync(UserId);
        return View((await planService.ClientSidePlans(UserId)).Where(p => !p.IsFree).ToList());
    }

    [HttpGet]
    public async Task<IActionResult> Checkout(int id, string? code)
    {
        var quote = await orders.QuoteAsync(UserId, id, code);
        if (quote.IsFailure)
        {
            ShowToasterErrorMessage(quote.Message);
            return RedirectToAction(nameof(Plans));
        }
        ViewBag.Gateways = await gateways.GetActiveGatewaysAsync();
        return View(quote.Value);
    }

    /// <summary>method: "wallet" pays from the balance now; "gate" sends the buyer to the bank; "split" uses the balance and the bank for the rest.</summary>
    [HttpPost]
    [EnableRateLimiting(SecurityExtensions.Payment)]
    public async Task<IActionResult> Pay(int id, string? code, string method, short gatewayId)
    {
        if (method == "wallet")
        {
            var paid = await orders.BuyWithWalletAsync(UserId, id, code, Ip);
            if (paid.IsFailure)
            {
                ShowToasterErrorMessage(paid.Message);
                return RedirectToAction(nameof(Checkout), new { id, code });
            }
            TempData["WalletPurchase"] = true;
            return Redirect("/payment/wallet-success");
        }

        if (method is not ("gate" or "split"))
        {
            ShowToasterErrorMessage("روش پرداخت را انتخاب کنید.");
            return RedirectToAction(nameof(Checkout), new { id, code });
        }

        var request = await orders.CreateGatewayPaymentAsync(UserId, id, code, gatewayId, Ip, useWallet: method == "split");
        if (request.IsFailure)
        {
            ShowToasterErrorMessage(request.Message);
            return RedirectToAction(nameof(Checkout), new { id, code });
        }
        return Redirect($"/start-pay/{request.Value.PaymentRequestId}");
    }

    public async Task<IActionResult> Orders() => View(await orders.GetUserOrdersAsync(UserId));

    public async Task<IActionResult> Order(int id)
    {
        var order = await orders.GetUserOrderAsync(UserId, id);
        return order.IsFailure ? NotFound() : View(order.Value);
    }
}
