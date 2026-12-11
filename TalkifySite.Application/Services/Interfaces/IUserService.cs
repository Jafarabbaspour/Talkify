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
    
    #endregion

    #region Account
    
    Task<Result<AccountOtpChallengeViewModel>> RegisterAsync(RegisterViewModel model);
    Task<Result<AccountOtpChallengeViewModel>> LoginAsync(LoginViewModel model);
    Task<Result<AuthenticateUserViewModel>> LoginWithPasswordAsync(LoginViewModel model);
    Task<Result<AuthenticateUserViewModel>> ConfirmOtpCodeAsync(int userId, string code);
    Task<Result> SendOtpCodeSmsAsync(string message, string mobile);
    Task<Result<AccountOtpChallengeViewModel>> ResendOtpCodeSmsAsync(int userId);
    Task<Result<DateTime>> GetActiveCodeExpireTimeAsync(int userId);
    Task<bool> IsSessionValidAsync(int userId, string? sessionStamp);

    #endregion
}