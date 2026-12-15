using TalkifySite.Web.Extensions;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Application.Extensions;
using TalkifySite.Application.Statics;
using TalkifySite.Domain.ViewModels.Order;
using TalkifySite.Domain.ViewModels.Setting;

namespace TalkifySite.Web.Areas.Userpanel.Controllers;

[AutoValidateAntiforgeryToken]
public class SubscriptionController(ISubscriptionService subscription, IOrderService orders, IPaymentGatewayService gateways, IPlanService planService,
    IOfficialInvoiceService officialInvoices) : UserpanelBaseController
{
    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private string? Ip => HttpContext.Connection.RemoteIpAddress?.ToString();

    public async Task<IActionResult> Index()
    {
        var overview = await subscription.GetOverviewAsync(UserId);
        await officialInvoices.FillAsync(UserId, overview.Orders);
        return View(overview);
    }

    public async Task<IActionResult> Plans()
    {
        ViewData["CurrentItemIds"] = await subscription.GetCurrentItemIdsAsync(UserId);
        return View((await planService.ClientSidePlans(UserId)).Where(p => !p.IsFree).ToList());
    }

    [HttpGet]
    public async Task<IActionResult> Checkout(int id, string? code, bool tax = false)
    {
        var quote = await orders.QuoteAsync(UserId, id, code, tax);
        if (quote.IsFailure)
        {
            ShowToasterErrorMessage(quote.Message);
            return RedirectToAction(nameof(Plans));
        }
        ViewBag.Gateways = await gateways.GetActiveGatewaysAsync();
        if (quote.Value.IsTaxed) quote.Value.Buyer = await officialInvoices.GetBuyerDetailsAsync(UserId);
        return View(quote.Value);
    }

    /// <summary>method: "wallet" pays from the balance now; "gate" sends the buyer to the bank; "split" uses the balance and the bank for the rest.</summary>
    [HttpPost]
    [EnableRateLimiting(SecurityExtensions.Payment)]
    public async Task<IActionResult> Pay(int id, string? code, string method, short gatewayId, bool tax = false)
    {
        if (method == "wallet")
        {
            var paid = await orders.BuyWithWalletAsync(UserId, id, code, Ip, withTax: tax);
            if (paid.IsFailure)
            {
                ShowToasterErrorMessage(paid.Message);
                return RedirectToAction(nameof(Checkout), new { id, code, tax });
            }
            TempData["WalletPurchase"] = true;
            return Redirect("/payment/wallet-success");
        }

        if (method is not ("gate" or "split"))
        {
            ShowToasterErrorMessage("روش پرداخت را انتخاب کنید.");
            return RedirectToAction(nameof(Checkout), new { id, code, tax });
        }

        var request = await orders.CreateGatewayPaymentAsync(UserId, id, code, gatewayId, Ip, useWallet: method == "split", withTax: tax);
        if (request.IsFailure)
        {
            ShowToasterErrorMessage(request.Message);
            return RedirectToAction(nameof(Checkout), new { id, code, tax });
        }
        return Redirect($"/start-pay/{request.Value.PaymentRequestId}");
    }

    /// <summary>The checkout modal's button: the details go to the account, then the page comes back with the official invoice ticked.</summary>
    [HttpPost]
    public async Task<IActionResult> SaveBuyerDetails(int id, string? code, TaxDetailsViewModel buyer)
    {
        if (!ModelState.IsValid)
        {
            ShowToasterErrorMessage(ModelState.Values.SelectMany(x => x.Errors).First().ErrorMessage);
            return RedirectToAction(nameof(Checkout), new { id, code });
        }
        await officialInvoices.SaveBuyerDetailsAsync(UserId, buyer);
        return RedirectToAction(nameof(Checkout), new { id, code, tax = true });
    }

    /// <summary>The orders list modal's button: the details go to the account, then a fee goes to the payment page and no fee files the request now.</summary>
    [HttpPost]
    public async Task<IActionResult> OfficialInvoiceDetails(int id, TaxDetailsViewModel buyer)
    {
        if (!ModelState.IsValid)
        {
            ShowToasterErrorMessage(ModelState.Values.SelectMany(x => x.Errors).First().ErrorMessage);
            return RedirectToAction(nameof(Orders));
        }
        var quote = await officialInvoices.QuoteAsync(UserId, id);
        if (quote.IsFailure)
        {
            ShowToasterErrorMessage(quote.Message);
            return RedirectToAction(nameof(Orders));
        }
        await officialInvoices.SaveBuyerDetailsAsync(UserId, buyer);
        if (quote.Value.Fee > 0) return RedirectToAction(nameof(OfficialInvoice), new { id });

        var filed = await officialInvoices.PayWithWalletAsync(UserId, id, Ip);
        if (filed.IsSuccess) ShowToasterSuccessMessage(filed.Message);
        else ShowToasterErrorMessage(filed.Message);
        return RedirectToAction(nameof(Orders));
    }

    /// <summary>The pre-invoice for the plan the buyer is looking at; nothing is saved.</summary>
    public async Task<IActionResult> PreInvoice(int id, string? code, bool tax = false)
    {
        var quote = await orders.QuoteAsync(UserId, id, code, tax);
        if (quote.IsFailure) return NotFound();
        var q = quote.Value;
        return await PaperAsync(new InvoiceDocument("پیش‌فاکتور", null, DateTime.Now, $"{q.PlanTitle} - {q.LengthTitle}",
            q.PlanPrice, q.DiscountAmount, q.TaxAmount), "pre-invoice.pdf");
    }

    /// <summary>The payment receipt of an order, from the prices stored with it; not the official invoice.</summary>
    public async Task<IActionResult> Receipt(int id)
    {
        var order = await orders.GetUserOrderAsync(UserId, id);
        // a receipt is for money that was paid; a fully discounted order has none
        if (order.IsFailure || order.Value.FinalAmount <= 0) return NotFound();
        var o = order.Value;
        await officialInvoices.FillAsync(UserId, [o]);
        return await PaperAsync(new InvoiceDocument("رسید پرداخت", o.TrackingCode, o.CreatedDate, $"{o.PlanTitle} - {o.LengthTitle}",
            o.PlanPrice, o.DiscountAmount, o.TaxAmount + o.TaxPaidLater, NumberLabel: "کد پیگیری"), $"receipt-{o.TrackingCode}.pdf");
    }

    private async Task<FileContentResult> PaperAsync(InvoiceDocument paper, string fileName) =>
        File(await officialInvoices.RenderAsync(UserId, paper), FileGeneratorStatics.PdfContentType, fileName);

    public async Task<IActionResult> Orders()
    {
        var list = await orders.GetUserOrdersAsync(UserId);
        await officialInvoices.FillAsync(UserId, list);
        return View(list);
    }

    [HttpGet]
    public async Task<IActionResult> OfficialInvoice(int id)
    {
        var quote = await officialInvoices.QuoteAsync(UserId, id);
        if (quote.IsFailure)
        {
            ShowToasterErrorMessage(quote.Message);
            return RedirectToAction(nameof(Orders));
        }
        ViewBag.Gateways = await gateways.GetActiveGatewaysAsync();
        return View(quote.Value);
    }

    [HttpPost]
    [EnableRateLimiting(SecurityExtensions.Payment)]
    public async Task<IActionResult> PayOfficialInvoice(int id, string method, short gatewayId)
    {
        if (method == "wallet")
        {
            var paid = await officialInvoices.PayWithWalletAsync(UserId, id, Ip);
            if (paid.IsFailure)
            {
                ShowToasterErrorMessage(paid.Message);
                return RedirectToAction(nameof(OfficialInvoice), new { id });
            }
            ShowToasterSuccessMessage(paid.Message);
            return RedirectToAction(nameof(Orders));
        }

        if (method is not ("gate" or "split"))
        {
            ShowToasterErrorMessage("روش پرداخت را انتخاب کنید.");
            return RedirectToAction(nameof(OfficialInvoice), new { id });
        }

        var request = await officialInvoices.CreateGatewayPaymentAsync(UserId, id, gatewayId, Ip, useWallet: method == "split");
        if (request.IsFailure)
        {
            ShowToasterErrorMessage(request.Message);
            return RedirectToAction(nameof(OfficialInvoice), new { id });
        }
        return Redirect($"/start-pay/{request.Value.PaymentRequestId}");
    }

    /// <summary>A post, so that nothing that only follows links can use up the one download.</summary>
    [HttpPost]
    public async Task<IActionResult> DownloadOfficialInvoice(int id)
    {
        var file = await officialInvoices.DownloadAsync(UserId, id);
        if (file.IsFailure)
        {
            ShowToasterErrorMessage(file.Message);
            return RedirectToAction(nameof(Orders));
        }
        return File(file.Value.Pdf, FileGeneratorStatics.PdfContentType, $"official-invoice-{file.Value.TrackingCode}.pdf");
    }

    public async Task<IActionResult> Order(int id)
    {
        var order = await orders.GetUserOrderAsync(UserId, id);
        if (order.IsFailure) return NotFound();
        await officialInvoices.FillAsync(UserId, [order.Value]);
        return View(order.Value);
    }
}
