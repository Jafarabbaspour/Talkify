using System.Security.Cryptography;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TalkifySite.Application.Extensions;
using TalkifySite.Application.Options;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Enums.Meeting;
using TalkifySite.Domain.Enums.Plan;
using TalkifySite.Domain.Models.Meeting;
using TalkifySite.Domain.Models.Plan;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Meeting;

namespace TalkifySite.Application.Services.Implementations;

public class MeetingService(
    IMeetingRepository meetings,
    IMeetingParticipantRepository participants,
    IUserPlanRepository userPlans,
    IUserRepository users,
    INotificationService notifications,
    ILiveKitService liveKit,
    IOptions<MeetingOptions> options,
    ILogger<MeetingService> logger) : IMeetingService
{
    private readonly MeetingOptions _o = options.Value;

    #region Limits

    /// <summary>The subscription's ceilings. Webinar passes sit beside it and only add recording storage.</summary>
    public async Task<MeetingLimits> GetLimitsAsync(int userId)
    {
        var now = DateTime.Now;
        var plan = (await userPlans.GetAllAsync(
                x => x.UserId == userId && !x.IsDeleted && x.StartDate <= now && (x.EndDate == null || x.EndDate > now)
                     && x.PlanItem.Plan.Product != PlanProduct.Webinar,
                default, "PlanItem.Plan"))
            .OrderByDescending(x => x.StartDate).FirstOrDefault();
        var passStorage = (await ActivePassesAsync(userId)).Select(x => x.PlanItem.StorageMb).DefaultIfEmpty(0).Max();

        if (plan is null || plan.PlanItem.Plan.IsFree)
            return new MeetingLimits(_o.FreeCapacity, _o.FreeMaxMinutes, plan?.PlanItem.Plan.Title ?? "رایگان", Math.Max(_o.FreeStorageMb, passStorage), _o.FreeMaxCameras);

        return new MeetingLimits(plan.PlanItem.CountOfUsers, plan.PlanItem.MaxMeetingMinutes, plan.PlanItem.Plan.Title,
            Math.Max(plan.PlanItem.StorageMb, passStorage), plan.PlanItem.MaxCameras);
    }

    public async Task<List<WebinarPass>> GetUnusedPassesAsync(int userId)
    {
        var passes = await ActivePassesAsync(userId);
        if (passes.Count == 0) return [];

        // a canceled webinar gives its pass back; one that ever went live does not, even if deleted later
        var used = (await meetings.GetAllAsync(x => x.HostUserId == userId && x.UserPlanId != null && x.Status != MeetingStatus.Canceled
                                                    && (x.StartedAt != null || !x.IsDeleted)))
            .Select(x => x.UserPlanId!.Value).ToHashSet();

        return passes.Where(x => !used.Contains(x.Id))
            .Select(x => new WebinarPass(x.Id, x.PlanItem.Plan.Title, x.PlanItem.CountOfUsers, x.PlanItem.MaxCameras))
            .ToList();
    }

    private async Task<List<UserPlan>> ActivePassesAsync(int userId)
    {
        var now = DateTime.Now;
        return (await userPlans.GetAllAsync(
            x => x.UserId == userId && !x.IsDeleted && x.StartDate <= now && (x.EndDate == null || x.EndDate > now)
                 && x.PlanItem.Plan.Product == PlanProduct.Webinar,
            default, "PlanItem.Plan")).ToList();
    }

    /// <summary>A session bought with a pass keeps that pass's ceilings; any other follows the host's subscription.</summary>
    private async Task<MeetingLimits> LimitsForAsync(Meeting m)
    {
        if (m.UserPlanId is not { } passId) return await GetLimitsAsync(m.HostUserId);
        var pass = await userPlans.FirstOrDefaultAsync(x => x.Id == passId && x.UserId == m.HostUserId, null, default, "PlanItem.Plan");
        return pass is null
            ? await GetLimitsAsync(m.HostUserId)
            : new MeetingLimits(pass.PlanItem.CountOfUsers, pass.PlanItem.MaxMeetingMinutes, pass.PlanItem.Plan.Title, pass.PlanItem.StorageMb, pass.PlanItem.MaxCameras);
    }

    #endregion

    #region Host side

    public async Task<Result<string>> CreateAsync(int userId, CreateMeetingViewModel model)
    {
        var limits = await GetLimitsAsync(userId);
        var instant = model.Type == MeetingType.Instant;

        DateTime startAt = DateTime.Now;
        if (!instant)
        {
            if (model.Date is null || model.Time is null)
                return Result.Failure<string>("تاریخ و ساعت جلسه را وارد کنید.");
            startAt = model.Date.Value.Date + model.Time.Value;
            if (startAt < DateTime.Now.AddMinutes(-5))
                return Result.Failure<string>("زمان جلسه گذشته است.");
        }
        if (LimitError(limits, model) is { } limitError) return Result.Failure<string>(limitError);

        var meeting = new Meeting
        {
            Code = await NewCodeAsync(),
            Title = model.Title.Trim(),
            Description = model.Description?.Trim(),
            HostUserId = userId,
            Type = model.Type,
            Status = MeetingStatus.Scheduled,
            StartAt = startAt,
            DurationMinutes = limits.MaxMinutes > 0 ? Math.Min(model.DurationMinutes, limits.MaxMinutes) : model.DurationMinutes,
            MaxParticipants = Math.Clamp(model.MaxParticipants, 2, limits.Capacity),
            PasswordHash = string.IsNullOrWhiteSpace(model.Password) ? null : model.Password.HashPassword(),
            WaitingRoom = model.WaitingRoom,
            AutoRecord = model.AutoRecord,
            AllowMic = model.AllowMic,
            AllowCamera = model.AllowCamera,
            AllowShare = model.AllowShare,
            AllowChat = model.AllowChat
        };

        await meetings.InsertAsync(meeting);
        await meetings.SaveChangesAsync();
        return Result.Success<string>(meeting.Code);
    }

    /// <summary>The plan's ceilings, said out loud instead of silently trimming what the user typed.</summary>
    private static string? LimitError(MeetingLimits limits, CreateMeetingViewModel m)
    {
        if (m.MaxParticipants > limits.Capacity) return $"طرح شما حداکثر {limits.Capacity} شرکت‌کننده را پشتیبانی می‌کند.";
        if (limits.MaxMinutes > 0 && m.DurationMinutes > limits.MaxMinutes) return $"طرح شما حداکثر {limits.MaxMinutes} دقیقه برای هر جلسه اجازه می‌دهد.";
        return null;
    }

    public async Task<CreateMeetingViewModel?> GetForEditAsync(int userId, int id)
    {
        var m = await meetings.FirstOrDefaultAsync(x => x.Id == id && x.HostUserId == userId && !x.IsDeleted && x.Status == MeetingStatus.Scheduled && x.Type == MeetingType.Scheduled);
        return m is null ? null : new CreateMeetingViewModel
        {
            Title = m.Title, Description = m.Description, Type = m.Type, Date = m.StartAt.Date, Time = m.StartAt.TimeOfDay,
            DurationMinutes = m.DurationMinutes, MaxParticipants = m.MaxParticipants, WaitingRoom = m.WaitingRoom, AutoRecord = m.AutoRecord,
            AllowMic = m.AllowMic, AllowCamera = m.AllowCamera, AllowShare = m.AllowShare, AllowChat = m.AllowChat
        };
    }

    /// <summary>Reschedules or retunes a meeting that has not started. A blank password keeps the current one.</summary>
    public async Task<Result> UpdateAsync(int userId, int id, CreateMeetingViewModel model)
    {
        var m = await meetings.FirstOrDefaultAsync(x => x.Id == id && x.HostUserId == userId && !x.IsDeleted && x.Status == MeetingStatus.Scheduled && x.Type == MeetingType.Scheduled);
        if (m is null) return Result.Failure("جلسه پیدا نشد یا دیگر قابل ویرایش نیست.");
        if (model.Date is null || model.Time is null) return Result.Failure("تاریخ و ساعت جلسه را وارد کنید.");
        var startAt = model.Date.Value.Date + model.Time.Value;
        if (startAt < DateTime.Now.AddMinutes(-5)) return Result.Failure("زمان جلسه گذشته است.");
        if (LimitError(await GetLimitsAsync(userId), model) is { } limitError) return Result.Failure(limitError);

        m.Title = model.Title.Trim();
        m.Description = model.Description?.Trim();
        m.StartAt = startAt;
        m.ReminderSent = false;
        m.DurationMinutes = model.DurationMinutes;
        m.MaxParticipants = model.MaxParticipants;
        if (!string.IsNullOrWhiteSpace(model.Password)) m.PasswordHash = model.Password.HashPassword();
        m.WaitingRoom = model.WaitingRoom;
        m.AutoRecord = model.AutoRecord;
        m.AllowMic = model.AllowMic;
        m.AllowCamera = model.AllowCamera;
        m.AllowShare = model.AllowShare;
        m.AllowChat = model.AllowChat;
        await meetings.SaveChangesAsync();
        return Result.Success();
    }

    public async Task<List<MeetingListItemViewModel>> GetUserMeetingsAsync(int userId, MeetingStatus? status) =>
        await meetings.GetAllAsync(
            x => new MeetingListItemViewModel
            {
                Id = x.Id, Code = x.Code, Title = x.Title, Type = x.Type, Status = x.Status,
                StartAt = x.StartAt, DurationMinutes = x.DurationMinutes,
                ParticipantCount = x.Participants.Count(p => p.Status != ParticipantStatus.Waiting && p.Status != ParticipantStatus.Denied)
            },
            x => x.HostUserId == userId && !x.IsDeleted && (status == null || x.Status == status));

    public async Task<MeetingDetailsViewModel?> GetDetailsAsync(int userId, int id)
    {
        var m = await meetings.FirstOrDefaultAsync(x => x.Id == id && x.HostUserId == userId && !x.IsDeleted, null, default, "Participants");
        if (m is null) return null;

        return new MeetingDetailsViewModel
        {
            Id = m.Id, Code = m.Code, Title = m.Title, Type = m.Type, Status = m.Status, StartAt = m.StartAt,
            DurationMinutes = m.DurationMinutes, Description = m.Description, HasPassword = m.PasswordHash != null,
            WaitingRoom = m.WaitingRoom, AutoRecord = m.AutoRecord, MaxParticipants = m.MaxParticipants,
            AllowMic = m.AllowMic, AllowCamera = m.AllowCamera, AllowShare = m.AllowShare, AllowChat = m.AllowChat,
            ParticipantCount = m.Participants.Count(p => p.JoinedAt != null),
            Participants = m.Participants.Where(p => p.JoinedAt != null).OrderBy(p => p.JoinedAt)
                .Select(p => new MeetingParticipantItemViewModel { Id = p.Id, Name = p.DisplayName, IsHost = p.IsHost, JoinedAt = p.JoinedAt, LeftAt = p.LeftAt })
                .ToList()
        };
    }

    public async Task<Result> CancelAsync(int userId, int id)
    {
        var m = await meetings.FirstOrDefaultAsync(x => x.Id == id && x.HostUserId == userId && !x.IsDeleted);
        if (m is null) return Result.Failure("جلسه پیدا نشد.");
        if (m.Status != MeetingStatus.Scheduled) return Result.Failure("فقط جلسه‌ای که شروع نشده لغو می‌شود.");

        m.Status = MeetingStatus.Canceled;
        meetings.Update(m);
        await meetings.SaveChangesAsync();
        return Result.Success();
    }

    public async Task<Result> DeleteAsync(int userId, int id)
    {
        var m = await meetings.FirstOrDefaultAsync(x => x.Id == id && x.HostUserId == userId && !x.IsDeleted);
        if (m is null) return Result.Failure("جلسه پیدا نشد.");
        if (m.Status == MeetingStatus.Live) return Result.Failure("جلسه در حال برگزاری را نمی‌شود حذف کرد.");

        meetings.SoftDelete(m);
        await meetings.SaveChangesAsync();
        return Result.Success();
    }

    #endregion

    #region Join side

    public async Task<MeetingLobbyViewModel?> GetLobbyAsync(string code, int? userId, string? displayName)
    {
        var m = await FindAsync(code);
        if (m is null) return null;

        var host = await users.GetByIdAsync(m.HostUserId);
        return new MeetingLobbyViewModel
        {
            Code = m.Code, Title = m.Title, Status = m.Status,
            HostName = host is null ? "" : NameOf(host.FirstName, host.LastName, host.Mobile),
            HasPassword = m.PasswordHash != null,
            IsWebinar = m.Type == MeetingType.Webinar,
            IsHost = userId == m.HostUserId,
            DefaultName = displayName ?? ""
        };
    }

    public async Task<Result<Guid>> JoinAsync(string code, int? userId, string? name, string? password, Guid? existingKey)
    {
        var m = await FindAsync(code);
        if (m is null || m.Status is MeetingStatus.Ended or MeetingStatus.Canceled)
            return Result.Failure<Guid>("این جلسه پایان یافته یا وجود ندارد.");

        var isHost = userId == m.HostUserId;
        if (m.Type == MeetingType.Webinar && !isHost)
            return Result.Failure<Guid>("برای ورود به وبینار باید از صفحه ثبت‌نام آن وارد شوید.");
        if (!isHost && m.PasswordHash != null && !(password ?? "").VerifyPassword(m.PasswordHash))
            return Result.Failure<Guid>("رمز جلسه درست نیست.");

        name = name?.Trim();
        if (string.IsNullOrEmpty(name) || name.Length > 60)
            return Result.Failure<Guid>("نام خود را بنویسید (حداکثر ۶۰ نویسه).");

        var p = existingKey is { } key ? await participants.FirstOrDefaultAsync(x => x.Key == key && x.MeetingId == m.Id) : null;
        if (p is { Status: ParticipantStatus.Denied })
            return Result.Failure<Guid>("میزبان ورود شما را نپذیرفت.");

        if (p is null)
        {
            if (m.IsLocked && !isHost) return Result.Failure<Guid>("میزبان این جلسه را قفل کرده است.");
            p = new MeetingParticipant { MeetingId = m.Id, Key = Guid.NewGuid() };
            await participants.InsertAsync(p);
        }
        p.UserId = userId;
        p.DisplayName = name;
        p.IsHost = isHost;
        // Waiting means "a person has to let me in": the host's own door (waiting room) or a host who is not here yet.
        p.Status = isHost || (!m.WaitingRoom && m.Status == MeetingStatus.Live) ? ParticipantStatus.Admitted : ParticipantStatus.Waiting;
        p.LeftAt = null;
        await participants.SaveChangesAsync();
        return Result.Success(p.Key);
    }

    public async Task<JoinState?> GetStateAsync(string code, Guid key)
    {
        var p = await participants.FirstOrDefaultAsync(x => x.Key == key && x.Meeting.Code == code, null, default, "Meeting");
        if (p is null) return null;
        var m = p.Meeting;

        if (m.Status is MeetingStatus.Ended or MeetingStatus.Canceled) return new JoinState("ended", false);

        // No waiting room: the guest only waits for the host to start.
        if (p.Status == ParticipantStatus.Waiting && !m.WaitingRoom && m.Status == MeetingStatus.Live)
        {
            p.Status = ParticipantStatus.Admitted;
            await participants.SaveChangesAsync();
        }
        return new JoinState(p.Status switch
        {
            ParticipantStatus.Admitted => "admitted",
            ParticipantStatus.Denied => "denied",
            ParticipantStatus.Left => "left",
            _ => "waiting"
        }, m.Status == MeetingStatus.Live);
    }

    public async Task<Result<RoomAccessViewModel>> GetRoomAccessAsync(string code, Guid key)
    {
        var p = await participants.FirstOrDefaultAsync(x => x.Key == key && x.Meeting.Code == code, null, default, "Meeting");
        if (p is null) return Result.Failure<RoomAccessViewModel>("نشست شما پیدا نشد. دوباره از لینک وارد شوید.");
        var m = p.Meeting;

        if (m.Status is MeetingStatus.Ended or MeetingStatus.Canceled || (m.ExpiresAt is { } end && end <= DateTime.Now))
            return Result.Failure<RoomAccessViewModel>("این جلسه پایان یافته است.");
        if (p.Status != ParticipantStatus.Admitted)
            return Result.Failure<RoomAccessViewModel>("هنوز اجازه ورود ندارید.");

        if (m.Status == MeetingStatus.Scheduled)
        {
            if (!p.IsHost) return Result.Failure<RoomAccessViewModel>("میزبان هنوز جلسه را شروع نکرده است.");
            try { await StartAsync(m); }
            catch (HttpRequestException e)
            {
                logger.LogError(e, "LiveKit is not reachable");
                return Result.Failure<RoomAccessViewModel>("سرور جلسه در دسترس نیست. کمی بعد دوباره تلاش کنید.");
            }
        }

        p.JoinedAt ??= DateTime.Now;
        p.Status = ParticipantStatus.Admitted;
        await participants.SaveChangesAsync();

        var (mic, camera, share, chat) = Rights(m, p);
        var ttl = m.ExpiresAt is { } stop ? stop - DateTime.Now : TimeSpan.FromHours(8);
        return Result.Success(new RoomAccessViewModel
        {
            Url = liveKit.ClientUrl,
            Token = liveKit.CreateToken(m.Code, Identity(p), p.DisplayName, p.IsHost, mic, camera, share, chat, ttl),
            IsHost = p.IsHost,
            Name = p.DisplayName,
            ExpiresAt = m.ExpiresAt
        });
    }

    public async Task<MeetingRoomViewModel?> GetRoomAsync(string code, Guid key)
    {
        var p = await participants.FirstOrDefaultAsync(x => x.Key == key && x.Meeting.Code == code && x.Status == ParticipantStatus.Admitted, null, default, "Meeting");
        return p is null ? null : new MeetingRoomViewModel
        {
            Code = p.Meeting.Code, Title = p.Meeting.Title, IsHost = p.IsHost, MaxCameras = p.Meeting.MaxCameras,
            AutoRecord = p.Meeting.AutoRecord, AllowChat = p.IsHost || p.Meeting.AllowChat, IsLocked = p.Meeting.IsLocked, IsViewer = p.Meeting.Type == MeetingType.Webinar && !p.IsHost,
            IsWebinar = p.Meeting.Type == MeetingType.Webinar, ChatClosed = p.Meeting.ChatClosed
        };
    }

    public async Task LeaveAsync(string code, Guid key)
    {
        var p = await participants.FirstOrDefaultAsync(x => x.Key == key && x.Meeting.Code == code);
        if (p is null || p.Status == ParticipantStatus.Left) return;
        p.Status = ParticipantStatus.Left;
        p.LeftAt = DateTime.Now;
        await participants.SaveChangesAsync();
    }

    #endregion

    #region Host actions

    public async Task<List<WaitingItemViewModel>> GetWaitingAsync(string code, int userId)
    {
        var m = await FindHostedAsync(code, userId);
        if (m is null) return [];
        return await participants.GetAllAsync(
            x => new WaitingItemViewModel { Id = x.Id, Name = x.DisplayName },
            x => x.MeetingId == m.Id && x.Status == ParticipantStatus.Waiting);
    }

    public async Task<Result> AdmitAsync(string code, int userId, int participantId, bool allow)
    {
        var m = await FindHostedAsync(code, userId);
        var p = m is null ? null : await participants.FirstOrDefaultAsync(x => x.Id == participantId && x.MeetingId == m.Id);
        if (p is null) return Result.Failure("شرکت‌کننده پیدا نشد.");

        p.Status = allow ? ParticipantStatus.Admitted : ParticipantStatus.Denied;
        await participants.SaveChangesAsync();
        return Result.Success();
    }

    public async Task<Result> RemoveParticipantAsync(string code, int userId, int participantId)
    {
        var m = await FindHostedAsync(code, userId);
        var p = m is null ? null : await participants.FirstOrDefaultAsync(x => x.Id == participantId && x.MeetingId == m.Id && !x.IsHost);
        if (p is null) return Result.Failure("شرکت‌کننده پیدا نشد.");

        // Denied also blocks the same browser from walking back in.
        p.Status = ParticipantStatus.Denied;
        p.LeftAt = DateTime.Now;
        await participants.SaveChangesAsync();
        await TryAsync(() => liveKit.RemoveParticipantAsync(m!.Code, Identity(p)));
        return Result.Success();
    }

    public async Task<string> CreateSessionAsync(Meeting m)
    {
        var limits = await LimitsForAsync(m);
        m.Code = await NewCodeAsync();
        m.Status = MeetingStatus.Scheduled;
        m.DurationMinutes = limits.MaxMinutes > 0 ? Math.Min(m.DurationMinutes, limits.MaxMinutes) : m.DurationMinutes;
        m.MaxParticipants = Math.Clamp(m.MaxParticipants, 2, limits.Capacity);
        await meetings.InsertAsync(m);
        await meetings.SaveChangesAsync();
        return m.Code;
    }

    public async Task<Result<Guid>> JoinAttendeeAsync(string code, int? userId, string name, Guid? existingKey)
    {
        var m = await FindAsync(code);
        if (m is null || m.Type != MeetingType.Webinar || m.Status != MeetingStatus.Live)
            return Result.Failure<Guid>("وبینار هنوز شروع نشده یا پایان یافته است.");

        var p = existingKey is { } key ? await participants.FirstOrDefaultAsync(x => x.Key == key && x.MeetingId == m.Id && !x.IsHost) : null;
        if (p is null)
        {
            p = new MeetingParticipant { MeetingId = m.Id, Key = Guid.NewGuid() };
            await participants.InsertAsync(p);
        }
        p.UserId = userId;
        p.DisplayName = name;
        p.IsHost = false;
        p.Status = ParticipantStatus.Admitted;
        p.LeftAt = null;
        await participants.SaveChangesAsync();
        return Result.Success(p.Key);
    }

    public async Task<Result<bool>> SetLockedAsync(string code, int userId, bool locked)
    {
        var m = await FindHostedAsync(code, userId);
        if (m is null) return Result.Failure<bool>("جلسه پیدا نشد.");
        m.IsLocked = locked;
        meetings.Update(m);
        await meetings.SaveChangesAsync();
        return Result.Success(locked);
    }

    /// <summary>Mutes one person's microphone, or everybody's but the host's when participantId is null. Mute is a request: the person can switch the mic back on.</summary>
    public async Task<Result> MuteAsync(string code, int userId, int? participantId)
    {
        var m = await FindHostedAsync(code, userId);
        if (m is null) return Result.Failure("جلسه پیدا نشد.");
        var hostIds = (await participants.GetAllAsync(x => x.MeetingId == m.Id && x.IsHost)).Select(Identity).ToHashSet();
        if (participantId is { } id && hostIds.Contains($"h{id}")) return Result.Failure("میزبان را نمی‌توان بی‌صدا کرد.");
        try { await liveKit.MuteMicrophonesAsync(m.Code, participantId is { } one ? $"p{one}" : null, hostIds); }
        catch (HttpRequestException e) { logger.LogWarning(e, "mute failed"); return Result.Failure("سرور جلسه در دسترس نیست."); }
        return Result.Success();
    }

    /// <summary>Closes or opens the chat for one attendee, or for everybody but the host when participantId is null.</summary>
    public async Task<Result> SetChatAsync(string code, int userId, int? participantId, bool blocked)
    {
        var m = await FindHostedAsync(code, userId);
        if (m is null) return Result.Failure("جلسه پیدا نشد.");

        var people = await participants.GetAllAsync(x => x.MeetingId == m.Id && !x.IsHost && x.Status == ParticipantStatus.Admitted
                                                        && (participantId == null || x.Id == participantId));
        if (participantId is null)
        {
            m.ChatClosed = blocked;
            meetings.Update(m);
        }
        else
        {
            if (people.Count == 0) return Result.Failure("شرکت‌کننده پیدا نشد.");
            people[0].ChatBlocked = blocked;
            participants.UpdateRange(people);
        }
        await meetings.SaveChangesAsync();
        return await PushRightsAsync(m, people);
    }

    /// <summary>Lets one webinar attendee use their microphone and camera, or takes that back.</summary>
    public async Task<Result> SetSpeakAsync(string code, int userId, int participantId, bool allow)
    {
        var m = await FindHostedAsync(code, userId);
        var p = m is not { Type: MeetingType.Webinar } ? null
            : await participants.FirstOrDefaultAsync(x => x.Id == participantId && x.MeetingId == m.Id && !x.IsHost && x.Status == ParticipantStatus.Admitted);
        if (p is null) return Result.Failure("شرکت‌کننده پیدا نشد.");

        p.CanSpeak = allow;
        await participants.SaveChangesAsync();
        return await PushRightsAsync(m!, [p]);
    }

    public async Task<Result> EndAsync(string code, int userId)
    {
        var m = await FindHostedAsync(code, userId);
        if (m is null) return Result.Failure("جلسه پیدا نشد.");
        await FinishAsync(m);
        return Result.Success();
    }

    public async Task EndExpiredAsync()
    {
        var now = DateTime.Now;
        var live = await meetings.GetAllAsync(x => x.Status == MeetingStatus.Live && !x.IsDeleted);
        foreach (var m in live)
        {
            var expired = m.ExpiresAt is { } end && end <= now;
            // Everyone closed their tab: the room is empty, so a meeting without a time limit would stay "live" forever.
            var abandoned = !expired && (m.StartedAt ?? m.CreatedDate) < now.AddMinutes(-10)
                            && await liveKit.CountParticipantsAsync(m.Code) == 0;
            if (expired || abandoned) await FinishAsync(m);
        }
    }

    /// <summary>Tells each host once, about 15 minutes ahead, that a scheduled meeting is about to start.</summary>
    public async Task SendRemindersAsync()
    {
        var now = DateTime.Now;
        var soon = await meetings.GetAllAsync(x => x.Status == MeetingStatus.Scheduled && !x.IsDeleted && !x.ReminderSent
            && x.StartAt > now && x.StartAt <= now.AddMinutes(15));
        foreach (var m in soon)
        {
            m.ReminderSent = true;
            meetings.Update(m);
            await meetings.SaveChangesAsync();   // mark first: a failed notification must not repeat every minute
            await notifications.CreateAsync(m.HostUserId, NotificationType.Reminder, "یادآوری جلسه",
                $"«{m.Title}» ساعت {m.StartAt:HH:mm} شروع می‌شود.", $"/m/{m.Code}");
        }
    }

    #endregion

    #region Helpers

    private async Task StartAsync(Meeting m)
    {
        // Room first: if LiveKit is down the meeting stays "scheduled" and the host can simply try again.
        await liveKit.CreateRoomAsync(m.Code, m.MaxParticipants);
        var limits = await LimitsForAsync(m);
        m.MaxCameras = limits.MaxCameras;
        m.Status = MeetingStatus.Live;
        m.StartedAt = DateTime.Now;
        m.ExpiresAt = limits.MaxMinutes > 0 ? DateTime.Now.AddMinutes(limits.MaxMinutes) : null;
        meetings.Update(m);
        await meetings.SaveChangesAsync();
    }

    private async Task FinishAsync(Meeting m)
    {
        m.Status = MeetingStatus.Ended;
        m.EndedAt = DateTime.Now;
        meetings.Update(m);

        // a spent pass stops lending its recording storage; the week leaves time to upload and download
        if (m.UserPlanId is { } passId && await userPlans.FirstOrDefaultAsync(x => x.Id == passId) is { } pass)
            pass.EndDate = m.EndedAt.Value.AddDays(7);

        var open = await participants.GetAllAsync(x => x.MeetingId == m.Id && x.Status != ParticipantStatus.Left && x.Status != ParticipantStatus.Denied);
        foreach (var p in open) { p.Status = ParticipantStatus.Left; p.LeftAt = m.EndedAt; }
        participants.UpdateRange(open);
        await meetings.SaveChangesAsync();
        await TryAsync(() => liveKit.DeleteRoomAsync(m.Code));
    }

    // the host's identity starts with "h" so the room knows who the teacher is, whatever name they use
    private static string Identity(MeetingParticipant p) => $"{(p.IsHost ? "h" : "p")}{p.Id}";

    private static (bool Mic, bool Camera, bool Share, bool Chat) Rights(Meeting m, MeetingParticipant p)
    {
        if (p.IsHost) return (true, true, true, true);
        var chat = m.AllowChat && !m.ChatClosed && !p.ChatBlocked;
        return m.Type == MeetingType.Webinar
            ? (p.CanSpeak, p.CanSpeak, false, chat)
            : (m.AllowMic, m.AllowCamera, m.AllowShare, chat);
    }

    // shortcut: one call per attendee; batch it if webinars grow to hundreds
    private async Task<Result> PushRightsAsync(Meeting m, IEnumerable<MeetingParticipant> people)
    {
        try
        {
            foreach (var p in people)
            {
                var (mic, camera, share, chat) = Rights(m, p);
                await liveKit.UpdatePermissionsAsync(m.Code, Identity(p), mic, camera, share, chat);
            }
        }
        catch (HttpRequestException e)
        {
            logger.LogWarning(e, "permission change failed");
            return Result.Failure("سرور جلسه در دسترس نیست.");
        }
        return Result.Success();
    }

    private async Task TryAsync(Func<Task> call)
    {
        try { await call(); }
        catch (Exception e) { logger.LogWarning(e, "LiveKit call failed"); }
    }

    private Task<Meeting?> FindAsync(string code) => meetings.FirstOrDefaultAsync(x => x.Code == code && !x.IsDeleted);

    private Task<Meeting?> FindHostedAsync(string code, int userId) =>
        meetings.FirstOrDefaultAsync(x => x.Code == code && x.HostUserId == userId && !x.IsDeleted);

    private async Task<string> NewCodeAsync()
    {
        // abc-defg-hij: 10 random letters (about 47 bits), not guessable by trying links.
        string Letters(int n) => string.Create(n, 0, (span, _) => { for (var i = 0; i < span.Length; i++) span[i] = (char)('a' + RandomNumberGenerator.GetInt32(26)); });
        string code;
        do { code = $"{Letters(3)}-{Letters(4)}-{Letters(3)}"; } while (await meetings.AnyAsync(x => x.Code == code));
        return code;
    }

    private static string NameOf(string? first, string? last, string fallback)
    {
        var full = $"{first} {last}".Trim();
        return full.Length > 0 ? full : fallback;
    }

    #endregion
}
