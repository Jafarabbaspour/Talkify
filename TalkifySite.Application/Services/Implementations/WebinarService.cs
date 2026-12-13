using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Enums.Meeting;
using TalkifySite.Domain.Models.Meeting;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Meeting;

namespace TalkifySite.Application.Services.Implementations;

public class WebinarService(
    IWebinarRepository webinars,
    IWebinarRegistrationRepository registrations,
    IMeetingRepository meetings,
    IMeetingService meetingService,
    INotificationService notifications) : IWebinarService
{
    public async Task<List<WebinarListItemViewModel>> ListAsync(int userId)
    {
        var mine = await webinars.GetAllAsync(x => x.OwnerUserId == userId && !x.IsDeleted, default, "Meeting", "Registrations");
        return mine.OrderByDescending(x => x.Meeting.StartAt).Select(ToItem).ToList();
    }

    public async Task<WebinarDetailsViewModel?> GetDetailsAsync(int userId, int id)
    {
        var w = await webinars.FirstOrDefaultAsync(x => x.Id == id && x.OwnerUserId == userId && !x.IsDeleted, null, default, "Meeting", "Registrations");
        if (w is null) return null;
        var item = ToItem(w);
        return new WebinarDetailsViewModel
        {
            Id = item.Id, Code = item.Code, Title = item.Title, StartAt = item.StartAt, Status = item.Status,
            Capacity = item.Capacity, Registered = item.Registered, Attended = item.Attended,
            Speaker = w.Speaker, Topics = w.Topics, Description = w.Meeting.Description,
            Registrants = w.Registrations.OrderBy(r => r.CreatedDate).Select(r => new WebinarRegistrantViewModel(r.Name, r.Mobile, r.Email, r.CreatedDate, r.Attended)).ToList()
        };
    }

    public async Task<Result<string>> CreateAsync(int userId, WebinarFormViewModel model)
    {
        var startAt = model.Date!.Value.Date + model.Time!.Value;
        if (startAt < DateTime.Now.AddMinutes(-5)) return Result.Failure<string>("زمان وبینار گذشته است.");

        // one at a time per host: two tabs must not spend the same pass twice
        return await webinars.RunExclusiveAsync($"plan-user-{userId}", async () =>
        {
            int capacityLimit;
            if (model.PassId is { } passId)
            {
                var pass = (await meetingService.GetUnusedPassesAsync(userId)).FirstOrDefault(x => x.UserPlanId == passId);
                if (pass is null) return Result.Failure<string>("این بلیت وبینار پیدا نشد یا قبلاً استفاده شده است.");
                capacityLimit = pass.Capacity;
            }
            else capacityLimit = (await meetingService.GetLimitsAsync(userId)).Capacity;

            var capacity = Math.Min(model.Capacity, capacityLimit);
            var code = await meetingService.CreateSessionAsync(new Meeting
            {
                HostUserId = userId, Type = MeetingType.Webinar, Title = model.Title.Trim(), Description = model.Description?.Trim(),
                StartAt = startAt, DurationMinutes = model.DurationMinutes, MaxParticipants = capacity + 1,
                WaitingRoom = false, AutoRecord = model.AutoRecord, UserPlanId = model.PassId,
                // These flags describe attendees: they watch and may type questions, never publish.
                AllowMic = false, AllowCamera = false, AllowShare = false, AllowChat = model.AllowChat
            });
            var meeting = await meetings.FirstOrDefaultAsync(x => x.Code == code);
            await webinars.InsertAsync(new Webinar { OwnerUserId = userId, MeetingId = meeting!.Id, Speaker = model.Speaker.Trim(), Topics = model.Topics?.Trim(), Capacity = capacity });
            await webinars.SaveChangesAsync();
            return Result.Success<string>(code);
        }, r => r.IsSuccess);
    }

    public async Task<Result> CancelAsync(int userId, int id)
    {
        var w = await webinars.FirstOrDefaultAsync(x => x.Id == id && x.OwnerUserId == userId && !x.IsDeleted, null, default, "Meeting");
        if (w is null) return Result.Failure("وبینار پیدا نشد.");
        if (w.Meeting.Status != MeetingStatus.Scheduled) return Result.Failure("فقط وبینار شروع‌نشده را می‌توان لغو کرد.");
        w.Meeting.Status = MeetingStatus.Canceled;
        meetings.Update(w.Meeting);
        await meetings.SaveChangesAsync();
        return Result.Success();
    }

    public async Task<WebinarPublicViewModel?> GetPublicAsync(string code, Guid? registrationKey)
    {
        var w = await webinars.FirstOrDefaultAsync(x => x.Meeting.Code == code && !x.IsDeleted, null, default, "Meeting", "Registrations");
        if (w is null) return null;
        var mine = registrationKey is { } key ? w.Registrations.FirstOrDefault(r => r.Key == key) : null;
        return new WebinarPublicViewModel
        {
            Code = code, Title = w.Meeting.Title, Description = w.Meeting.Description, Speaker = w.Speaker, Topics = w.Topics,
            StartAt = w.Meeting.StartAt, Status = w.Meeting.Status, Remaining = Math.Max(0, w.Capacity - w.Registrations.Count),
            IsRegistered = mine is not null, RegisteredName = mine?.Name
        };
    }

    public async Task<Result<Guid>> RegisterAsync(string code, WebinarRegisterViewModel model)
    {
        var w = await webinars.FirstOrDefaultAsync(x => x.Meeting.Code == code && !x.IsDeleted, null, default, "Meeting");
        if (w is null || w.Meeting.Status is MeetingStatus.Ended or MeetingStatus.Canceled)
            return Result.Failure<Guid>("ثبت‌نام این وبینار بسته است.");

        var taken = 0;
        var reg = new WebinarRegistration { WebinarId = w.Id, Name = model.Name.Trim(), Mobile = model.Mobile, Email = model.Email?.Trim(), Key = Guid.NewGuid() };

        // one registration at a time per webinar: counting and taking the seat must be one step
        var seat = await registrations.RunExclusiveAsync($"webinar-{w.Id}", async () =>
        {
            // The same mobile number registering again gets its existing ticket back instead of a second seat.
            var existing = await registrations.FirstOrDefaultAsync(r => r.WebinarId == w.Id && r.Mobile == model.Mobile);
            if (existing is not null) return Result.Success(existing.Key);

            taken = await registrations.CountAsync(r => r.WebinarId == w.Id);
            if (taken >= w.Capacity) return Result.Failure<Guid>("ظرفیت ثبت‌نام تکمیل شده است.");

            await registrations.InsertAsync(reg);
            await registrations.SaveChangesAsync();
            return Result.Success(reg.Key);
        }, r => r.IsSuccess);

        if (seat.IsSuccess && seat.Value == reg.Key)
            await notifications.CreateAsync(w.OwnerUserId, NotificationType.People, "ثبت‌نام تازه در وبینار",
                $"{reg.Name} در «{w.Meeting.Title}» ثبت‌نام کرد. ({taken + 1} از {w.Capacity})", $"/Userpanel/Webinars/Details/{w.Id}");
        return seat;
    }

    public async Task<Result<Guid>> EnterAsync(string code, Guid registrationKey, int? userId, Guid? existingRoomKey)
    {
        var reg = await registrations.FirstOrDefaultAsync(x => x.Key == registrationKey && x.Webinar.Meeting.Code == code, null, default, "Webinar");
        if (reg is null) return Result.Failure<Guid>("ابتدا در وبینار ثبت‌نام کنید.");

        var joined = await meetingService.JoinAttendeeAsync(code, userId, reg.Name, existingRoomKey);
        if (joined.IsSuccess && !reg.Attended)
        {
            reg.Attended = true;
            await registrations.SaveChangesAsync();
        }
        return joined;
    }

    private static WebinarListItemViewModel ToItem(Webinar w) => new()
    {
        Id = w.Id, Code = w.Meeting.Code, Title = w.Meeting.Title, StartAt = w.Meeting.StartAt, Status = w.Meeting.Status,
        Capacity = w.Capacity, Registered = w.Registrations.Count, Attended = w.Registrations.Count(r => r.Attended)
    };
}
