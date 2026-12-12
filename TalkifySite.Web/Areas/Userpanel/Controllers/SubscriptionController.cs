using TalkifySite.Web.Extensions;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.ViewModels.Order;

namespace TalkifySite.Web.Areas.Userpanel.Controllers;

[AutoValidateAntiforgeryToken]
public class SubscriptionController(ISubscriptionService subscription, IOrderService orders, IPaymentGatewayService gateways) : UserpanelBaseController
{
    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private string? Ip => HttpContext.Connection.RemoteIpAddress?.ToString();

    public async Task<IActionResult> Index() => View(await subscription.GetOverviewAsync(UserId));

    public async Task<IActionResult> Plans() => View(await subscription.GetPlansAsync(UserId));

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

    /// <summary>method: "wallet" pays from the balance now; a gateway id sends the buyer to the bank.</summary>
    [HttpPost]
    [EnableRateLimiting(SecurityExtensions.Payment)]
    public async Task<IActionResult> Pay(int id, string? code, string method)
    {
        if (method == "wallet")
        {
            var paid = await orders.BuyWithWalletAsync(UserId, id, code, Ip);
            if (paid.IsFailure)
            {
                ShowToasterErrorMessage(paid.Message);
                return RedirectToAction(nameof(Checkout), new { id, code });
            }
            ShowToasterSuccessMessage("طرح شما فعال شد.");
            return RedirectToAction(nameof(Index));
        }

        if (!short.TryParse(method, out var gatewayId))
        {
            ShowToasterErrorMessage("روش پرداخت را انتخاب کنید.");
            return RedirectToAction(nameof(Checkout), new { id, code });
        }

        var request = await orders.CreateGatewayPaymentAsync(UserId, id, code, gatewayId, Ip);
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
