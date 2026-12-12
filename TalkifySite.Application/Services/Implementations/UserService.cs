using System.Text.RegularExpressions;
using System.Threading.RateLimiting;
using Microsoft.EntityFrameworkCore;
using TalkifySite.Application.Extensions;
using TalkifySite.Application.Mappers.UserMappings;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Application.Statics;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Enums.Common;
using TalkifySite.Domain.Enums.User;
using TalkifySite.Domain.Models.User;
using TalkifySite.Domain.ViewModels.Client.User;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Admin.User;

namespace TalkifySite.Application.Services.Implementations;

public class UserService(
    IUserRepository userRepository,
    ISmsService smsService
) : IUserService
{
    #region Admin

    public async Task<Result<AdminFilterUsersViewModel>> FilterAsync(AdminFilterUsersViewModel filter)
    {
        filter ??= new();

        var conditions = Filter.GenerateConditions<User>();
        var orders = Filter.GenerateOrders<User>();

        #region Filter

        if (!string.IsNullOrWhiteSpace(filter.FirstName))
            conditions.Add(x => EF.Functions.Like(x.FirstName, $"%{filter.FirstName}%"));

        if (!string.IsNullOrWhiteSpace(filter.LastName))
            conditions.Add(x => EF.Functions.Like(x.LastName, $"%{filter.LastName}%"));

        if (!string.IsNullOrWhiteSpace(filter.Mobile))
            conditions.Add(x => EF.Functions.Like(x.Mobile, $"%{filter.Mobile}%"));

        switch (filter.UserActiveStatus)
        {
            case UserActiveStatus.Active:
                conditions.Add(x => x.IsActive);
                break;

            case UserActiveStatus.Disabled:
                conditions.Add(x => !x.IsActive);
                break;
        }

        switch (filter.FilterOrderBy)
        {
            case FilterOrderBy.Descending:
                orders.Add(x => x.CreatedDate, FilterOrderBy.Descending);
                break;

            case FilterOrderBy.Ascending:
                orders.Add(x => x.CreatedDate);
                break;
        }

        switch (filter.DeleteStatus)
        {
            case DeleteStatus.Deleted:
                conditions.Add(x => x.IsDeleted);
                break;

            case DeleteStatus.NotDeleted:
                conditions.Add(x => !x.IsDeleted);
                break;
        }

        #endregion

        await userRepository.FilterAsync(filter, conditions, x => x.MapToAdminUserViewModel(), orders);
        return filter;
    }

    public async Task<Result<AdminUserViewModel>> GetByIdAsync(int id)
    {
        if (id < 1)
            return Result.Failure<AdminUserViewModel>(ErrorMessages.BadRequestError);

        var user = await userRepository.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

        if (user is null)
            return Result.Failure<AdminUserViewModel>(ErrorMessages.NotFoundError);

        return user.MapToAdminUserViewModel();
    }

    public async Task<Result<AdminUpdateUserViewModel>> FillModelForUpdateAsync(int id)
    {
        if (id < 1)
            return Result.Failure<AdminUpdateUserViewModel>(ErrorMessages.BadRequestError);

        var user = await userRepository.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

        if (user is null)
            return Result.Failure<AdminUpdateUserViewModel>(ErrorMessages.NotFoundError);

        return user.MapToAdminUpdateUserViewModel();
    }


    public async Task<Result> CreateAsync(AdminCreateUserViewModel model)
    {
        #region Validations

        if (!model.Mobile.IsNullOrEmptyOrWhiteSpace() && await userRepository.AnyAsync(x => x.Mobile == model.Mobile && !x.IsDeleted))
            return Result.Failure(string.Format(ErrorMessages.ConflictError, "شماره موبایل"));

        // an admin-set password follows the same rule as one the user picks
        if (!model.Password.IsNullOrEmptyOrWhiteSpace())
        {
            var strength = CheckNewPassword(model.Password, model.Password);
            if (strength.IsFailure)
                return Result.Failure(strength.Message!);
        }

        #endregion

        var user = model.MapToUser();

        #region Add User Avatar

        if (model.AvatarImageFile is not null)
        {
            var result = await model.AvatarImageFile.AddImageToServer(FilePaths.UserOriginalAvatar, 300, 300,
                FilePaths.UserThumbAvatar);

            if (result.IsFailure)
                return Result.Failure(result.Message!);

            user.AvatarImageName = result.Value;
        }

        #endregion

        await userRepository.InsertAsync(user);
        try
        {
            await userRepository.SaveChangesAsync();
        }
        catch (Microsoft.EntityFrameworkCore.DbUpdateException)
        {
            // another request registered this mobile between the check and the insert
            return Result.Failure(string.Format(ErrorMessages.ConflictError, "شماره موبایل"));
        }

        return Result.Success(SuccessMessages.InsertSuccessfullyDone);
    }

    public async Task<Result> UpdateAsync(AdminUpdateUserViewModel model)
    {
        #region Validations

        if (model.Id < 1)
            return Result.Failure(ErrorMessages.BadRequestError);

        if (model.IsActive && await userRepository.AnyAsync(x => x.Mobile == model.Mobile && x.Id != model.Id && !x.IsDeleted))
            return Result.Failure(string.Format(ErrorMessages.ConflictActiveUserError, "ویرایش"));

        #endregion

        var user = await userRepository.FirstOrDefaultAsync(x => x.Id == model.Id && !x.IsDeleted);

        if (user is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        user.MapToUser(model);
        if (!model.Password.IsNullOrEmptyOrWhiteSpace())
        {
            var strength = CheckNewPassword(model.Password, model.Password);
            if (strength.IsFailure)
                return Result.Failure(strength.Message!);

            user.Password = model.Password!.HashPassword();
        }
        
        #region Add User Avatar

        if (model.AvatarImageFile is not null)
        {
            var result = await model.AvatarImageFile.AddImageToServer(FilePaths.UserOriginalAvatar, 300, 300,
                FilePaths.UserThumbAvatar, deleteFileName: user.AvatarImageName);

            if (result.IsFailure)
                return Result.Failure(result.Message!);

            user.AvatarImageName = result.Value;
        }

        #endregion

        userRepository.Update(user);
        await userRepository.SaveChangesAsync();

        return Result.Success(SuccessMessages.UpdateSuccessfullyDone);
    }

    public async Task<Result> DeleteOrRecoverAsync(int id)
    {
        if (id < 1)
            return Result.Failure(ErrorMessages.BadRequestError);

        var user = await userRepository.GetByIdAsync(id);

        if (user is null)
            return Result.Failure(ErrorMessages.NotFoundError);
        
        if (!user.Mobile.IsNullOrEmptyOrWhiteSpace() && await userRepository.AnyAsync(x => x.Mobile == user.Mobile && x.Id != user.Id && !x.IsDeleted))
            return Result.Failure(string.Format(ErrorMessages.ConflictActiveUserError, "بازگردانی"));


        var result = userRepository.SoftDeleteOrRecover(user);

        await userRepository.SaveChangesAsync();


        return Result.Success(SuccessMessages.RecoverSuccess);
    }

    #endregion

    #region Account

    public async Task<Result<AccountOtpChallengeViewModel>> RegisterAsync(RegisterViewModel model)
    {
        var mobile = NormalizeMobile(model?.PhoneNumber);
        if (!IsValidMobile(mobile))
            return Result.Failure<AccountOtpChallengeViewModel>(ErrorMessages.MobileNotValidError);

        var user = await userRepository.FirstOrDefaultAsync(x => x.Mobile == mobile && !x.IsDeleted);
        if (user is { IsActive: false })
            return Result.Failure<AccountOtpChallengeViewModel>(ErrorMessages.UserNotActiveError);

        if (user is not null)
            return Result.Failure<AccountOtpChallengeViewModel>(
                "با این شماره قبلاً حساب ساخته‌اید؛ اگر حساب دارید، از صفحه ورود استفاده کنید.");

        user = UserMapper.MapToNewUser(mobile);
        await userRepository.InsertAsync(user);
        try
        {
            await userRepository.SaveChangesAsync();
        }
        catch (Microsoft.EntityFrameworkCore.DbUpdateException)
        {
            // another request registered this mobile between the check and the insert
            return Result.Failure<AccountOtpChallengeViewModel>(string.Format(ErrorMessages.ConflictError, "شماره موبایل"));
        }

        return await CreateOtpChallengeAsync(user);
    }

    public async Task<Result<AccountOtpChallengeViewModel>> LoginAsync(LoginViewModel model)
    {
        var mobile = NormalizeMobile(model?.PhoneNumber);
        if (!IsValidMobile(mobile))
            return Result.Failure<AccountOtpChallengeViewModel>(ErrorMessages.MobileNotValidError);

        var user = await userRepository.FirstOrDefaultAsync(x => x.Mobile == mobile && !x.IsDeleted);
        if (user is null)
            return Result.Failure<AccountOtpChallengeViewModel>(
                "حسابی با این شماره پیدا نشد؛ برای ادامه ابتدا ثبت‌نام کنید.");

        if (!user.IsActive)
            return Result.Failure<AccountOtpChallengeViewModel>(ErrorMessages.UserNotActiveError);

        return await CreateOtpChallengeAsync(user);
    }

    public async Task<Result<AuthenticateUserViewModel>> LoginWithPasswordAsync(LoginViewModel model)
    {
        var mobile = NormalizeMobile(model?.PhoneNumber);
        if (!IsValidMobile(mobile))
            return Result.Failure<AuthenticateUserViewModel>(ErrorMessages.MobileNotValidError);

        // per account, so guesses from many addresses add up; unknown mobiles count too, so it tells nothing.
        // sign-in by one-time code stays open, so nobody can lock a user out of their account this way
        using (var permit = PasswordTries.AttemptAcquire(mobile))
        {
            if (!permit.IsAcquired)
                return Result.Failure<AuthenticateUserViewModel>(ErrorMessages.TooManyPasswordTriesError);
        }

        // one message for unknown mobile, no password and wrong password, so accounts cannot be probed
        var user = await userRepository.FirstOrDefaultAsync(x => x.Mobile == mobile && !x.IsDeleted);
        if (user is null || string.IsNullOrEmpty(model!.Password) || string.IsNullOrEmpty(user.Password) ||
            !model.Password.VerifyPassword(user.Password))
            return Result.Failure<AuthenticateUserViewModel>(ErrorMessages.MobileOrPasswordNotValidError);

        if (!user.IsActive)
            return Result.Failure<AuthenticateUserViewModel>(ErrorMessages.UserNotActiveError);

        return user.MapToAuthenticateUserViewModel();
    }

    public async Task<Result<AuthenticateUserViewModel>> ConfirmOtpCodeAsync(int userId, string code)
    {
        if (userId < 1 || string.IsNullOrWhiteSpace(code))
            return Result.Failure<AuthenticateUserViewModel>(ErrorMessages.BadRequestError);

        var normalizedCode = NormalizeDigits(code);
        if (!Regex.IsMatch(normalizedCode, @"^[0-9]{6}$"))
            return Result.Failure<AuthenticateUserViewModel>(ErrorMessages.InvalidConfirmationCode);

        var user = await userRepository.FirstOrDefaultAsync(x => x.Id == userId && !x.IsDeleted);
        if (user is null)
            return Result.Failure<AuthenticateUserViewModel>(ErrorMessages.UserNotFoundError);

        var used = await UseCodeAsync(user, normalizedCode);
        if (used.IsFailure)
            return Result.Failure<AuthenticateUserViewModel>(used.Message!);

        if (!user.IsActive)
            return Result.Failure<AuthenticateUserViewModel>(ErrorMessages.UserNotActiveError);

        return user.MapToAuthenticateUserViewModel();
    }

    public async Task<Result> SendOtpCodeSmsAsync(string message, string mobile, string? code = null)
    {
        Result smsSendResult;
        byte retryCount = 0;
        do
        {
            smsSendResult = code is null
                ? await smsService.SendSmsAsync(mobile, message)
                : await smsService.SendOtpAsync(mobile, code, message);
            retryCount++;
        } while (smsSendResult.IsFailure && retryCount <= 5);

        return smsSendResult.IsSuccess
            ? Result.Success(SuccessMessages.OtpSentSuccessfullyDone)
            : Result.Failure(message: ErrorMessages.SmsDidNotSendError);
    }

    public async Task<Result<AccountOtpChallengeViewModel>> ResendOtpCodeSmsAsync(int userId)
    {
        if (userId < 1)
            return Result.Failure<AccountOtpChallengeViewModel>(ErrorMessages.BadRequestError);

        var user = await userRepository.FirstOrDefaultAsync(x => x.Id == userId && !x.IsDeleted);
        if (user is null)
            return Result.Failure<AccountOtpChallengeViewModel>(ErrorMessages.UserNotFoundError);

        if (string.IsNullOrEmpty(user.ActiveCode) || user.ActiveCodeExpireTime is null)
            return Result.Failure<AccountOtpChallengeViewModel>(ErrorMessages.ExpireConfirmCodeError);

        if (DateTime.Now < user.ActiveCodeExpireTime)
            return Result.Failure<AccountOtpChallengeViewModel>(ErrorMessages.ActiveCodeExpireDateTime);

        return await CreateOtpChallengeAsync(user);
    }

    public async Task<Result<DateTime>> GetActiveCodeExpireTimeAsync(int userId)
    {
        var user = await userRepository.FirstOrDefaultAsync(x => x.Id == userId && !x.IsDeleted);
        if (user?.ActiveCodeExpireTime is null || string.IsNullOrEmpty(user.ActiveCode))
            return Result.Failure<DateTime>(ErrorMessages.ExpireConfirmCodeError);

        return Result.Success(user.ActiveCodeExpireTime.Value);
    }

    public async Task<bool> IsSessionValidAsync(int userId, string? sessionStamp)
    {
        var user = await userRepository.FirstOrDefaultAsync(x => x.Id == userId && !x.IsDeleted);
        return user is { IsActive: true } && sessionStamp == SessionStamp.Of(user.Id, user.Mobile, user.Password);
    }

    /// <summary>Password tries of one account. shortcut: in memory, so each application instance counts alone.</summary>
    private static readonly PartitionedRateLimiter<string> PasswordTries =
        PartitionedRateLimiter.Create<string, string>(mobile => RateLimitPartition.GetSlidingWindowLimiter(mobile,
            _ => new SlidingWindowRateLimiterOptions
            {
                PermitLimit = 10, Window = TimeSpan.FromMinutes(15), SegmentsPerWindow = 3
            }));

    /// <summary>How many tries one code allows.</summary>
    private const int MaxCodeAttempts = 5;

    private async Task<Result> UseCodeAsync(User user, string code)
    {
        var storedCode = user.ActiveCode;
        if (string.IsNullOrEmpty(storedCode) || user.ActiveCodeExpireTime is null ||
            user.ActiveCodeExpireTime <= DateTime.Now)
            return Result.Failure(ErrorMessages.ExpireConfirmCodeError);

        // the try is counted before the code is compared
        if (!await userRepository.TryUseCodeAttemptAsync(user.Id, storedCode, MaxCodeAttempts))
            return Result.Failure(ErrorMessages.TooManyCodeAttemptsError);

        if (storedCode != code)
            return Result.Failure(ErrorMessages.InvalidConfirmationCode);

        if (!await userRepository.TryConsumeCodeAsync(user.Id, storedCode))
            return Result.Failure(ErrorMessages.ExpireConfirmCodeError);

        // keep the tracked user in step, or a later Update would write the used code back
        user.ActiveCode = null;
        user.ActiveCodeExpireTime = null;
        user.ActiveCodeAttempts = 0;
        return Result.Success();
    }

    private async Task<Result<AccountOtpChallengeViewModel>> CreateOtpChallengeAsync(User user)
    {
        // while a code is alive no new one is sent: asking again must neither reset the tries nor send more sms
        if (string.IsNullOrEmpty(user.ActiveCode) || user.ActiveCodeExpireTime is null ||
            user.ActiveCodeExpireTime <= DateTime.Now)
        {
            var previousCode = user.ActiveCode;
            string code;
            do
            {
                code = Common.GenerateRandomNumericCode(6);
            } while (code == previousCode);

            var expires = DateTime.Now.AddMinutes(2);
            if (await userRepository.TryIssueCodeAsync(user.Id, code, expires))
            {
                var sendResult = await SendOtpCodeSmsAsync(string.Format(SmsMessages.ConfirmationCode, code), user.Mobile, code);
                if (sendResult.IsFailure)
                {
                    await userRepository.ExpireCodeAsync(user.Id, code);
                    return Result.Failure<AccountOtpChallengeViewModel>(sendResult.Message ?? ErrorMessages.SmsDidNotSendError);
                }
            }

            // ours, or that of the request which issued the code a moment earlier
            user.ActiveCodeExpireTime = expires;
        }

        return Result.Success(new AccountOtpChallengeViewModel
        {
            UserId = user.Id,
            PhoneNumber = user.Mobile,
            ActiveCodeExpireTime = user.ActiveCodeExpireTime!.Value
        }, SuccessMessages.OtpSentSuccessfullyDone);
    }

    private static bool IsValidMobile(string mobile) => Regex.IsMatch(mobile, @"^09[0-9]{9}$");

    private static string NormalizeMobile(string? mobile)
    {
        var normalized = Regex.Replace(NormalizeDigits(mobile ?? string.Empty), "[^0-9]", string.Empty);

        if (normalized.StartsWith("0098", StringComparison.Ordinal))
            return $"0{normalized[4..]}";

        return normalized.StartsWith("98", StringComparison.Ordinal) && normalized.Length == 12
            ? $"0{normalized[2..]}"
            : normalized;
    }

    // Persian and Arabic digits to 0-9
    private static string NormalizeDigits(string value) =>
        string.Concat(value.Select(c => char.IsDigit(c) ? (char)('0' + (int)char.GetNumericValue(c)) : c));

    #endregion

    #region Client

    public async Task<Result<ClientUserViewModel>> GetByIdForUserPanelAsync(int id)
    {
        if (id < 1)
            return Result.Failure<ClientUserViewModel>(ErrorMessages.BadRequestError);

        var user = await userRepository.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

        if (user is null)
            return Result.Failure<ClientUserViewModel>(ErrorMessages.NotFoundError);

        return user.MapToClientUserViewModel();
    }

    public async Task<Result<ClientUpdateUserViewModel>> FillModelForUserPanelUpdateAsync(int id)
    {
        if (id < 1)
            return Result.Failure<ClientUpdateUserViewModel>(ErrorMessages.BadRequestError);

        var user = await userRepository.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

        if (user is null)
            return Result.Failure<ClientUpdateUserViewModel>(ErrorMessages.NotFoundError);

        return user.MapToClientUpdateUserViewModel();
    }

    public async Task<Result> UpdateAsync(ClientUpdateUserViewModel model)
    {
        if (model.Id < 1)
            return Result.Failure(ErrorMessages.BadRequestError);

        var user = await userRepository.FirstOrDefaultAsync(x => x.Id == model.Id && !x.IsDeleted);

        if (user is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        user.MapToUser(model);

        userRepository.Update(user);
        await userRepository.SaveChangesAsync();

        return Result.Success(SuccessMessages.UpdateSuccessfullyDone);
    }

    public async Task<Result> ChangePasswordAsync(ClientChangePasswordViewModel model)
    {
        // the code is checked: without it this would set anyone's password
        var result = await SetPasswordWithCodeAsync(model.UserId, new ClientSetPasswordWithCodeViewModel
        {
            Code = model.Code,
            NewPassword = model.NewPassword,
            ConfirmNewPassword = model.ConfirmNewPassword
        });

        return result.IsSuccess
            ? Result.Success(SuccessMessages.ChangePasswordSuccess)
            : Result.Failure(result.Message ?? ErrorMessages.SomethingWentWrong);
    }

    public async Task<bool> HasPasswordAsync(int userId) =>
        userId > 0 && await userRepository.AnyAsync(x => x.Id == userId && !x.IsDeleted && x.Password != null && x.Password != "");

    public async Task<Result<AuthenticateUserViewModel>> ChangePasswordAsync(int userId, ClientChangeCurrentPasswordViewModel model)
    {
        if (userId < 1 || model is null)
            return Result.Failure<AuthenticateUserViewModel>(ErrorMessages.BadRequestError);

        var user = await userRepository.FirstOrDefaultAsync(x => x.Id == userId && !x.IsDeleted);
        if (user is null)
            return Result.Failure<AuthenticateUserViewModel>(ErrorMessages.UserNotFoundError);

        // no password yet: only the SMS code path may set one
        if (string.IsNullOrEmpty(user.Password))
            return Result.Failure<AuthenticateUserViewModel>("هنوز رمزی ندارید؛ از بخش «تعیین رمز» با کد پیامکی رمز بسازید.");

        // the current password can be guessed here too, so it counts against a limit of its own
        using (var permit = PasswordTries.AttemptAcquire($"change:{user.Id}"))
        {
            if (!permit.IsAcquired)
                return Result.Failure<AuthenticateUserViewModel>(ErrorMessages.TooManyPasswordTriesError);
        }

        if (string.IsNullOrEmpty(model.CurrentPassword) || !model.CurrentPassword.VerifyPassword(user.Password))
            return Result.Failure<AuthenticateUserViewModel>("رمز فعلی درست نیست.");

        return await StoreNewPasswordAsync(user, model.NewPassword, model.ConfirmNewPassword);
    }

    public async Task<Result<AuthenticateUserViewModel>> SetPasswordWithCodeAsync(int userId, ClientSetPasswordWithCodeViewModel model)
    {
        if (userId < 1 || model is null || string.IsNullOrWhiteSpace(model.Code))
            return Result.Failure<AuthenticateUserViewModel>(ErrorMessages.BadRequestError);

        // check the new password before the code, so a weak password does not use up the code
        var strength = CheckNewPassword(model.NewPassword, model.ConfirmNewPassword);
        if (strength.IsFailure)
            return Result.Failure<AuthenticateUserViewModel>(strength.Message!);

        var normalizedCode = NormalizeDigits(model.Code.Trim());
        if (!Regex.IsMatch(normalizedCode, @"^[0-9]{6}$"))
            return Result.Failure<AuthenticateUserViewModel>(ErrorMessages.InvalidConfirmationCode);

        var user = await userRepository.FirstOrDefaultAsync(x => x.Id == userId && !x.IsDeleted);
        if (user is null)
            return Result.Failure<AuthenticateUserViewModel>(ErrorMessages.UserNotFoundError);

        var used = await UseCodeAsync(user, normalizedCode);
        if (used.IsFailure)
            return Result.Failure<AuthenticateUserViewModel>(used.Message!);

        return await StoreNewPasswordAsync(user, model.NewPassword, model.ConfirmNewPassword);
    }

    public async Task<Result<AuthenticateUserViewModel>> GetAuthenticateUserAsync(int userId)
    {
        var user = await userRepository.FirstOrDefaultAsync(x => x.Id == userId && !x.IsDeleted && x.IsActive);
        return user is null
            ? Result.Failure<AuthenticateUserViewModel>(ErrorMessages.UserNotFoundError)
            : user.MapToAuthenticateUserViewModel();
    }

    /// <summary>The project's strength rule: at least 8 characters with upper- and lower-case letters.</summary>
    private static Result CheckNewPassword(string? newPassword, string? confirmNewPassword)
    {
        if (string.IsNullOrEmpty(newPassword) || newPassword.Length > 128)
            return Result.Failure(ErrorMessages.BadRequestError);

        if (newPassword != confirmNewPassword)
            return Result.Failure(ErrorMessages.PasswordCompareError);

        return newPassword.PasswordIsValid();
    }

    private async Task<Result<AuthenticateUserViewModel>> StoreNewPasswordAsync(User user, string newPassword, string confirmNewPassword)
    {
        var strength = CheckNewPassword(newPassword, confirmNewPassword);
        if (strength.IsFailure)
            return Result.Failure<AuthenticateUserViewModel>(strength.Message!);

        user.Password = newPassword.HashPassword();
        await UpdateUserPasswordAsync(user);

        // the session stamp includes the hash: other devices are signed out, this one gets a new sign-in
        return Result.Success(user.MapToAuthenticateUserViewModel(), SuccessMessages.ChangePasswordSuccess);
    }

    public async Task<Result<string>> UpdateAvatar(ClientUpdateUserAvatarViewModel model)
    {
        if (model.UserId < 1)
            return Result.Failure<string>(ErrorMessages.BadRequestError);

        var user = await userRepository.FirstOrDefaultAsync(x => x.Id == model.UserId && !x.IsDeleted);

        if (user is null)
            return Result.Failure<string>(ErrorMessages.NotFoundError);

        var result = await model.Avatar.AddImageToServer(FilePaths.UserOriginalAvatar, 300, 300, FilePaths.UserThumbAvatar, deleteFileName: user.AvatarImageName);
        if (result.IsFailure)
            return Result.Failure<string>(result.Message);

        user.AvatarImageName = result.Value;

        userRepository.Update(user);
        await userRepository.SaveChangesAsync();

        return Result.Success(FilePaths.UserOriginalAvatar + result.Value, SuccessMessages.UpdateAvatarSuccessfullyDone);
    }

    public async Task<Result<string>> DeleteAvatar(int id)
    {
        if (id < 1)
            return Result.Failure<string>(ErrorMessages.BadRequestError);

        var user = await userRepository.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

        if (user is null)
            return Result.Failure<string>(ErrorMessages.NotFoundError);

        user.AvatarImageName?.DeleteImage(FilePaths.UserOriginalAvatar, FilePaths.UserThumbAvatar);
        user.AvatarImageName = null;

        userRepository.Update(user);
        await userRepository.SaveChangesAsync();

        return Result.Success(FilePaths.UserOriginalAvatar + FilePaths.DefaultUserImageName, SuccessMessages.DeleteAvatarSuccessfullyDone);
    }


    public async Task<Result<ClientOtpCodeForPasswordViewModel>> SendConfirmationCodeAsync(int userId)
    {
        if (userId < 1)
            return Result.Failure<ClientOtpCodeForPasswordViewModel>(ErrorMessages.BadRequestError);

        var user = await userRepository.FirstOrDefaultAsync(s => s.Id == userId && !s.IsDeleted);

        if (user is null) return Result.Failure<ClientOtpCodeForPasswordViewModel>(ErrorMessages.UserNotFoundError);

        if (string.IsNullOrEmpty(user.Mobile))
            return Result.Failure<ClientOtpCodeForPasswordViewModel>(ErrorMessages.SomethingWentWrong);

        if (DateTime.Now < user.ActiveCodeExpireTime)
            return Result.Failure<ClientOtpCodeForPasswordViewModel>(ErrorMessages.ActiveCodeExpireDateTime);

        var randomCode = Common.GenerateRandomNumericCode(6);
        while (user.ActiveCode == randomCode)
        {
            randomCode = Common.GenerateRandomNumericCode(6);
        }

        var expires = DateTime.Now.AddMinutes(1.5);
        if (!await userRepository.TryIssueCodeAsync(user.Id, randomCode, expires))
            return Result.Failure<ClientOtpCodeForPasswordViewModel>(ErrorMessages.ActiveCodeExpireDateTime);
        user.ActiveCode = randomCode;
        user.ActiveCodeExpireTime = expires;

        return (await SendOtpCodeSmsAsync(string.Format(SmsMessages.ConfirmationCodeForPassword,user.ActiveCode), user.Mobile, user.ActiveCode)).IsSuccess
            ? Result.Success(user.MapToClientOtpCodeForPasswordViewModel(), SuccessMessages.OtpSentSuccessfullyDone)
            : Result.Failure<ClientOtpCodeForPasswordViewModel>(ErrorMessages.SmsDidNotSendError);
    }

    #endregion

    #region Helpers

    private async Task UpdateUserPasswordAsync(User user)
    {
        userRepository.Update(user);
        await userRepository.SaveChangesAsync();
    }

    #endregion
}