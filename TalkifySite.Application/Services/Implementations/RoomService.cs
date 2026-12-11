using System.Security.Cryptography;
using TalkifySite.Application.Extensions;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Enums.Meeting;
using TalkifySite.Domain.Models.Meeting;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Meeting;

namespace TalkifySite.Application.Services.Implementations;

public class RoomService(IRoomRepository rooms, IMeetingRepository meetings, IMeetingService meetingService) : IRoomService
{
    private const int MaxRoomsPerUser = 20;

    public async Task<List<RoomListItemViewModel>> ListAsync(int userId)
    {
        var mine = await rooms.GetAllAsync(x => x.OwnerUserId == userId && !x.IsDeleted);
        var ids = mine.Select(x => x.Id).ToList();
        var sessions = await meetings.GetAllAsync(x => x.RoomId != null && ids.Contains(x.RoomId.Value));
        return mine.OrderByDescending(x => x.CreatedDate).Select(r =>
        {
            var own = sessions.Where(s => s.RoomId == r.Id).ToList();
            return new RoomListItemViewModel
            {
                Id = r.Id, Name = r.Name, Description = r.Description, Slug = r.Slug, Capacity = r.Capacity, Access = r.Access,
                HasPassword = r.PasswordHash != null,
                IsOpen = own.Any(s => s.Status == MeetingStatus.Live),
                LastActivity = own.Select(s => s.EndedAt ?? s.StartedAt).Where(d => d != null).OrderByDescending(d => d).FirstOrDefault()
            };
        }).ToList();
    }

    public async Task<RoomFormViewModel?> GetAsync(int userId, int id)
    {
        var r = await rooms.FirstOrDefaultAsync(x => x.Id == id && x.OwnerUserId == userId && !x.IsDeleted);
        return r is null ? null : new RoomFormViewModel { Id = r.Id, Name = r.Name, Description = r.Description, Capacity = r.Capacity, Access = r.Access };
    }

    public async Task<Result> SaveAsync(int userId, RoomFormViewModel model)
    {
        var limits = await meetingService.GetLimitsAsync(userId);
        if (model.Access == RoomAccess.Password && model.Id == 0 && string.IsNullOrWhiteSpace(model.Password))
            return Result.Failure("برای دسترسی «با رمز»، رمز را بنویسید.");

        Room? room;
        if (model.Id == 0)
        {
            if (await rooms.CountAsync(x => x.OwnerUserId == userId && !x.IsDeleted) >= MaxRoomsPerUser)
                return Result.Failure($"حداکثر {MaxRoomsPerUser} اتاق می‌توانید داشته باشید.");
            room = new Room { OwnerUserId = userId, Slug = await NewSlugAsync() };
            await rooms.InsertAsync(room);
        }
        else
        {
            room = await rooms.FirstOrDefaultAsync(x => x.Id == model.Id && x.OwnerUserId == userId && !x.IsDeleted);
            if (room is null) return Result.Failure("اتاق پیدا نشد.");
        }

        room.Name = model.Name.Trim();
        room.Description = model.Description?.Trim();
        room.Capacity = Math.Clamp(model.Capacity, 2, limits.Capacity);
        room.Access = model.Access;
        if (model.Access != RoomAccess.Password) room.PasswordHash = null;
        else if (!string.IsNullOrWhiteSpace(model.Password)) room.PasswordHash = model.Password.HashPassword();
        await rooms.SaveChangesAsync();
        return Result.Success();
    }

    public async Task<Result> DeleteAsync(int userId, int id)
    {
        var room = await rooms.FirstOrDefaultAsync(x => x.Id == id && x.OwnerUserId == userId && !x.IsDeleted);
        if (room is null) return Result.Failure("اتاق پیدا نشد.");
        rooms.SoftDelete(room);
        await rooms.SaveChangesAsync();
        return Result.Success();
    }

    public async Task<RoomOpenResult> OpenAsync(string slug, int? userId)
    {
        var room = await rooms.FirstOrDefaultAsync(x => x.Slug == slug && !x.IsDeleted);
        if (room is null) return new RoomOpenResult(null, false, "این اتاق وجود ندارد.");
        if (room.Access == RoomAccess.SignedIn && userId is null) return new RoomOpenResult(null, true, null);

        // One open session per room: a guest who arrives first waits for the owner in the same session.
        var open = (await meetings.GetAllAsync(x => x.RoomId == room.Id && (x.Status == MeetingStatus.Scheduled || x.Status == MeetingStatus.Live)))
            .OrderByDescending(x => x.Id).FirstOrDefault();
        if (open is not null) return new RoomOpenResult(open.Code, false, null);

        var code = await meetingService.CreateSessionAsync(new Meeting
        {
            RoomId = room.Id, HostUserId = room.OwnerUserId, Type = MeetingType.Room, Title = room.Name, Description = room.Description,
            StartAt = DateTime.Now, DurationMinutes = 480, MaxParticipants = room.Capacity,
            PasswordHash = room.Access == RoomAccess.Password ? room.PasswordHash : null,
            WaitingRoom = room.Access == RoomAccess.Approval,
            AllowMic = true, AllowCamera = true, AllowShare = true, AllowChat = true
        });
        return new RoomOpenResult(code, false, null);
    }

    private async Task<string> NewSlugAsync()
    {
        string slug;
        do { slug = Convert.ToHexString(RandomNumberGenerator.GetBytes(4)).ToLowerInvariant(); } while (await rooms.AnyAsync(x => x.Slug == slug));
        return slug;
    }
}
