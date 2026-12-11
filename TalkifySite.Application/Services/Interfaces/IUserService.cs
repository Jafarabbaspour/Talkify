using TalkifySite.Domain.ViewModels.Client.User;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Admin.User;

namespace TalkifySite.Application.Services.Interfaces;

public interface IUserService
{
    #region Admin

    Task<Result<AdminFilterUsersViewModel>> FilterAsync(AdminFilterUsersViewModel filter);
    Task<Result<AdminUserViewModel>> GetByIdAsync(int id);
    Task<Result<AdminUpdateUserViewModel>> FillModelForUpdateAsync(int id);

    Task<Result> CreateAsync(AdminCreateUserViewModel model);
    Task<Result> UpdateAsync(AdminUpdateUserViewModel model);
    Task<Result> DeleteOrRecoverAsync(int id);

    #endregion

    #region Client

    Task<Result<ClientUserViewModel>> GetByIdForUserPanelAsync(int id);  
    Task<Result<ClientUpdateUserViewModel>> FillModelForUserPanelUpdateAsync(int id);
    Task<Result> UpdateAsync(ClientUpdateUserViewModel model);
    Task<Result> ChangePasswordAsync(ClientChangePasswordViewModel model);
    Task<Result<string>> UpdateAvatar(ClientUpdateUserAvatarViewModel model);   
    Task<Result<string>> DeleteAvatar(int id);     
    Task<Result<ClientOtpCodeForPasswordViewModel>> SendConfirmationCodeAsync(int userId);

    /// <summary>Whether the account can sign in with a password (accounts made by SMS code have none).</summary>
    Task<bool> HasPasswordAsync(int userId);

    /// <summary>Change the password after checking the current one. Returns the new sign-in, since the old one ends.</summary>
    Task<Result<AuthenticateUserViewModel>> ChangePasswordAsync(int userId, ClientChangeCurrentPasswordViewModel model);

    /// <summary>Set a password after checking a code sent by SMS. Returns the new sign-in, since the old one ends.</summary>
    Task<Result<AuthenticateUserViewModel>> SetPasswordWithCodeAsync(int userId, ClientSetPasswordWithCodeViewModel model);

    /// <summary>A fresh sign-in of the user, e.g. after the name changed.</summary>
    Task<Result<AuthenticateUserViewModel>> GetAuthenticateUserAsync(int userId);

    #endregion

    #region Account
    
    Task<Result<AccountOtpChallengeViewModel>> RegisterAsync(RegisterViewModel model);
    Task<Result<AccountOtpChallengeViewModel>> LoginAsync(LoginViewModel model);
    Task<Result<AuthenticateUserViewModel>> LoginWithPasswordAsync(LoginViewModel model);
    Task<Result<AuthenticateUserViewModel>> ConfirmOtpCodeAsync(int userId, string code);
    Task<Result> SendOtpCodeSmsAsync(string message, string mobile, string? code = null);
    Task<Result<AccountOtpChallengeViewModel>> ResendOtpCodeSmsAsync(int userId);
    Task<Result<DateTime>> GetActiveCodeExpireTimeAsync(int userId);
    Task<bool> IsSessionValidAsync(int userId, string? sessionStamp);

    #endregion
}