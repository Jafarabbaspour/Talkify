using TalkifySite.Web.Extensions;
using Microsoft.AspNetCore.RateLimiting;
using TalkifySite.Domain.Enums.Captcha;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.ViewModels.Client.Ticket;
using TalkifySite.Domain.ViewModels.Client.TicketMessage;

namespace TalkifySite.Web.Areas.Userpanel.Controllers;

[AutoValidateAntiforgeryToken]
public class TicketsController(
    ITicketService tickets,
    ITicketMessageService ticketMessages,
    ITicketPriorityService priorities,
    ICaptchaService captchaService) : UserpanelBaseController
{
    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public async Task<IActionResult> Index()
    {
        await FillPrioritiesAsync();
        return View(await tickets.GetUserTicketsAsync(UserId));
    }

    [HttpGet]
    public async Task<IActionResult> New()
    {
        await FillPrioritiesAsync();
        return View(new ClientCreateTicketViewModel { Message = new ClientCreateTicketMessageViewModel() });
    }

    [HttpPost]
    [EnableRateLimiting(SecurityExtensions.Ticket)]
    public async Task<IActionResult> New(ClientCreateTicketViewModel model)
    {
        // owner and sender come from the sign-in, never from the form; files are not taken here
        model.UserId = UserId;
        model.Message ??= new ClientCreateTicketMessageViewModel();
        model.Message.SenderId = UserId;
        model.Message.TicketId = 0;
        model.Message.Attachment = null;

        if (string.IsNullOrWhiteSpace(model.Message.Message))
            ModelState.AddModelError("Message.Message", "شرح مشکل را بنویسید.");

        if (!ModelState.IsValid)
        {
            await FillPrioritiesAsync();
            return View(model);
        }

        var captcha = await captchaService.VerifyAsync(CaptchaSection.Ticket, Request.Form);
        if (captcha.IsFailure)
        {
            ShowToasterErrorMessage(captcha.Message!);
            await FillPrioritiesAsync();
            return View(model);
        }

        var result = await tickets.CreateAsync(model);
        if (result.IsFailure)
        {
            ShowToasterErrorMessage(result.Message!);
            await FillPrioritiesAsync();
            return View(model);
        }

        ShowToasterSuccessMessage("تیکت ثبت شد. پاسخ پشتیبانی همین‌جا نمایش داده می‌شود.");
        return RedirectToAction(nameof(Details), new { id = result.Value });
    }

    public async Task<IActionResult> Details(int id)
    {
        var result = await tickets.GetByIdForUserPanelAsync(id, UserId);
        return result.IsFailure ? NotFound() : View(result.Value);
    }

    [HttpPost]
    [EnableRateLimiting(SecurityExtensions.Ticket)]
    public async Task<IActionResult> Reply(int id, [Bind(nameof(ClientCreateTicketMessageViewModel.Message))] ClientCreateTicketMessageViewModel model)
    {
        model.TicketId = id;
        model.SenderId = UserId;
        model.Attachment = null;

        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(model.Message))
        {
            ShowToasterErrorMessage(ModelState.Values.SelectMany(x => x.Errors).FirstOrDefault()?.ErrorMessage ?? "پاسخ را بنویسید.");
            return RedirectToAction(nameof(Details), new { id });
        }

        var result = await ticketMessages.CreateAsync(model);
        if (result.IsFailure)
        {
            // not the owner (or no such ticket): same answer as for a ticket that does not exist
            if (result.Message == Domain.Shared.ErrorMessages.NotFoundError) return NotFound();
            ShowToasterErrorMessage(result.Message!);
        }
        else
        {
            ShowToasterSuccessMessage("پاسخ شما فرستاده شد.");
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> ToggleClose(int id)
    {
        var result = await tickets.ToggleCloseTicketForUserAsync(id, UserId);
        if (result.IsFailure)
        {
            if (result.Message == Domain.Shared.ErrorMessages.NotFoundError) return NotFound();
            ShowToasterErrorMessage(result.Message!);
        }
        else
        {
            ShowToasterSuccessMessage(result.Message!);
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task FillPrioritiesAsync() =>
        ViewBag.Priorities = (await priorities.GetSelectListAsync()).Value;
}
