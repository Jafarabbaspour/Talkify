using TalkifySite.Domain.Enums.Meeting;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Meeting;

namespace TalkifySite.Application.Services.Interfaces;

public interface IContactService
{
    Task<List<ContactListItemViewModel>> ListAsync(int userId, ContactGroup? group, string? query);
    Task<ContactFormViewModel?> GetAsync(int userId, int id);
    Task<Result> SaveAsync(int userId, ContactFormViewModel model);
    Task<Result> DeleteAsync(int userId, int id);
    /// <summary>Invites contacts to a meeting the user hosts: an in-app notification for members, an email for the rest. Returns how many were invited.</summary>
    Task<Result<int>> InviteAsync(int userId, string meetingCode, List<int> contactIds, string meetingUrl);
}
