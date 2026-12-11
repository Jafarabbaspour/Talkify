using System.Net;
using TalkifySite.Application.DTOs;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Enums.Meeting;
using TalkifySite.Domain.Models.Meeting;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Meeting;
using Microsoft.Extensions.Logging;

namespace TalkifySite.Application.Services.Implementations;

public class ContactService(
    IContactRepository contacts,
    IUserRepository users,
    IMeetingRepository meetings,
    INotificationService notifications,
    IEmailSenderService email,
    ILogger<ContactService> logger) : IContactService
{
    private const int MaxContactsPerUser = 2000;

    public async Task<List<ContactListItemViewModel>> ListAsync(int userId, ContactGroup? group, string? query)
    {
        var rows = await contacts.GetAllAsync(x => x.OwnerUserId == userId && !x.IsDeleted && (group == null || x.Group == group));
        if (!string.IsNullOrWhiteSpace(query))
        {
            var q = query.Trim();
            rows = rows.Where(x => x.Name.Contains(q, StringComparison.OrdinalIgnoreCase) || (x.Email?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false) || (x.Mobile?.Contains(q) ?? false)).ToList();
        }
        var mobiles = rows.Where(r => r.Mobile != null).Select(r => r.Mobile!).Distinct().ToList();
        var members = (await users.GetAllAsync(u => mobiles.Contains(u.Mobile) && !u.IsDeleted)).Select(u => u.Mobile).ToHashSet();

        return rows.OrderByDescending(x => x.LastInteractionAt ?? x.CreatedDate).Select(c => new ContactListItemViewModel
        {
            Id = c.Id, Name = c.Name, Email = c.Email, Mobile = c.Mobile, Group = c.Group, LastInteractionAt = c.LastInteractionAt,
            IsMember = c.Mobile != null && members.Contains(c.Mobile)
        }).ToList();
    }

    public async Task<ContactFormViewModel?> GetAsync(int userId, int id)
    {
        var c = await contacts.FirstOrDefaultAsync(x => x.Id == id && x.OwnerUserId == userId && !x.IsDeleted);
        return c is null ? null : new ContactFormViewModel { Id = c.Id, Name = c.Name, Email = c.Email, Mobile = c.Mobile, Group = c.Group };
    }

    public async Task<Result> SaveAsync(int userId, ContactFormViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Email) && string.IsNullOrWhiteSpace(model.Mobile))
            return Result.Failure("ایمیل یا شماره موبایل مخاطب را وارد کنید.");

        Contact? c;
        if (model.Id == 0)
        {
            if (await contacts.CountAsync(x => x.OwnerUserId == userId && !x.IsDeleted) >= MaxContactsPerUser) return Result.Failure("به سقف تعداد مخاطبان رسیده‌اید.");
            c = new Contact { OwnerUserId = userId };
            await contacts.InsertAsync(c);
        }
        else
        {
            c = await contacts.FirstOrDefaultAsync(x => x.Id == model.Id && x.OwnerUserId == userId && !x.IsDeleted);
            if (c is null) return Result.Failure("مخاطب پیدا نشد.");
        }
        c.Name = model.Name.Trim();
        c.Email = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email.Trim();
        c.Mobile = string.IsNullOrWhiteSpace(model.Mobile) ? null : model.Mobile.Trim();
        c.Group = model.Group;
        await contacts.SaveChangesAsync();
        return Result.Success();
    }

    public async Task<Result> DeleteAsync(int userId, int id)
    {
        var c = await contacts.FirstOrDefaultAsync(x => x.Id == id && x.OwnerUserId == userId && !x.IsDeleted);
        if (c is null) return Result.Failure("مخاطب پیدا نشد.");
        contacts.SoftDelete(c);
        await contacts.SaveChangesAsync();
        return Result.Success();
    }

    public async Task<Result<int>> InviteAsync(int userId, string meetingCode, List<int> contactIds, string meetingUrl)
    {
        var m = await meetings.FirstOrDefaultAsync(x => x.Code == meetingCode && x.HostUserId == userId && !x.IsDeleted
            && (x.Status == MeetingStatus.Scheduled || x.Status == MeetingStatus.Live));
        if (m is null) return Result.Failure<int>("جلسه پیدا نشد یا پایان یافته است.");

        var chosen = await contacts.GetAllAsync(x => x.OwnerUserId == userId && !x.IsDeleted && contactIds.Contains(x.Id));
        var host = await users.GetByIdAsync(userId);
        var hostName = $"{host?.FirstName} {host?.LastName}".Trim();
        if (hostName.Length == 0) hostName = "یک کاربر تاکیفای";
        var when = m.Status == MeetingStatus.Live ? "هم‌اکنون" : m.StartAt.ToString("yyyy/MM/dd HH:mm");

        var invited = 0;
        foreach (var c in chosen)
        {
            var member = c.Mobile is null ? null : await users.FirstOrDefaultAsync(u => u.Mobile == c.Mobile && !u.IsDeleted);
            if (member is not null)
            {
                await notifications.CreateAsync(member.Id, NotificationType.Invite, $"{hostName} شما را دعوت کرد", $"{m.Title} · {when}", $"/m/{m.Code}");
                invited++;
            }
            else if (!string.IsNullOrWhiteSpace(c.Email))
            {
                try
                {
                    var body = $"<div dir=\"rtl\"><p>{WebUtility.HtmlEncode(hostName)} شما را به جلسه «{WebUtility.HtmlEncode(m.Title)}» دعوت کرده است.</p><p>زمان: {WebUtility.HtmlEncode(when)}</p><p><a href=\"{WebUtility.HtmlEncode(meetingUrl)}\">ورود به جلسه</a></p></div>";
                    var sent = await email.SendAsync(new SendMailRequestDto { From = "تاکیفای", To = c.Email, Subject = $"دعوت به جلسه {m.Title}", Title = "دعوت به جلسه", Body = body });
                    if (sent.IsSuccess) invited++;
                }
                catch (Exception e) { logger.LogWarning(e, "invite email failed"); }
            }
            c.LastInteractionAt = DateTime.Now;
        }
        await contacts.SaveChangesAsync();
        return invited == 0 ? Result.Failure<int>("دعوتی ارسال نشد. مخاطب باید کاربر تاکیفای باشد (موبایل) یا ایمیل داشته باشد.") : Result.Success(invited);
    }
}
