using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Meeting;

namespace TalkifySite.Application.Services.Interfaces;

public interface IWebinarService
{
    Task<List<WebinarListItemViewModel>> ListAsync(int userId);
    Task<WebinarDetailsViewModel?> GetDetailsAsync(int userId, int id);
    Task<Result<string>> CreateAsync(int userId, WebinarFormViewModel model);
    Task<Result> CancelAsync(int userId, int id);

    // Public registration page /w/{code}
    Task<WebinarPublicViewModel?> GetPublicAsync(string code, Guid? registrationKey);
    Task<Result<Guid>> RegisterAsync(string code, WebinarRegisterViewModel model);
    /// <summary>A registered attendee enters the live webinar. Returns the room key for the meeting cookie.</summary>
    Task<Result<Guid>> EnterAsync(string code, Guid registrationKey, int? userId, Guid? existingRoomKey);
}
