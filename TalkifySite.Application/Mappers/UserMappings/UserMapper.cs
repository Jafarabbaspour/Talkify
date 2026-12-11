using TalkifySite.Application.Extensions;
using TalkifySite.Domain.Extensions;
using TalkifySite.Domain.Models.User;
using TalkifySite.Domain.ViewModels.Admin.User;
using TalkifySite.Domain.ViewModels.Client.User;

namespace TalkifySite.Application.Mappers.UserMappings;

public static class UserMapper
{
    #region Admin

    public static AdminUserViewModel MapToAdminUserViewModel(this User model) =>
        new()
        {
            Id = model.Id,
            Mobile = model.Mobile,
            FirstName = model.FirstName,
            LastName = model.LastName,
            IsActive = model.IsActive,
            AvatarImageName = model.AvatarImageName,
            CreatedDate = model.CreatedDate,
            IsDeleted = model.IsDeleted,
        };

    public static User MapToUser(this AdminCreateUserViewModel model) =>
        new()
        {
            Mobile = model.Mobile,
            FirstName = model.FirstName,
            LastName = model.LastName,
            Password = model.Password?.HashPassword(),
            ActiveCode = Common.GenerateRandomNumericCode(6),
            IsActive = true
        };

    public static void MapToUser(this User user, AdminUpdateUserViewModel model)
    {
        user.IsActive = model.IsActive;
        user.FirstName = model.FirstName;
        user.LastName = model.LastName;
    }

    public static AdminUpdateUserViewModel MapToAdminUpdateUserViewModel(this User model) =>
        new()
        {
            Id = model.Id,
            Mobile = model.Mobile,
            FirstName = model.FirstName,
            LastName = model.LastName,
            Password = model.Password,
            AvatarImageName = model.AvatarImageName,
            IsActive = model.IsActive
        };

    #endregion

    #region Account

    public static AuthenticateUserViewModel MapToAuthenticateUserViewModel(this User model) => 
        new()
        {
            Mobile = model.Mobile,
            FullName = model.GetUserDisplayName(),
            UserId = model.Id,
            SessionStamp = SessionStamp.Of(model.Id, model.Mobile, model.Password)
        };
    

    public static ClientOtpCodeForPasswordViewModel MapToClientOtpCodeForPasswordViewModel(this User model) =>
        new()
        {
            ActiveCodeExpireDateTime = model.ActiveCodeExpireTime!.Value.ToJavaScriptDateTimeStandard()
        };

    public static User MapToNewUser(string mobile) =>
        new()
        {
            Mobile = mobile,
            IsActive = true
        };

    #endregion

    #region Client

    public static ClientUserViewModel MapToClientUserViewModel(this User model) =>
        new()
        {
            Id = model.Id,
            FirstName = model.FirstName,
            LastName = model.LastName,
            Mobile = model.Mobile,
            AvatarImageName = model.AvatarImageName,
            CreatedDate = model.CreatedDate
        };

    public static ClientUpdateUserViewModel MapToClientUpdateUserViewModel(this User model) =>
        new()
        {
            Id = model.Id,
            FirstName = model.FirstName,
            LastName = model.LastName,
            Mobile = model.Mobile
        };

    public static void MapToUser(this User user, ClientUpdateUserViewModel model)
    {
        user.FirstName = model.FirstName;
        user.LastName = model.LastName;
    }

    #endregion
}