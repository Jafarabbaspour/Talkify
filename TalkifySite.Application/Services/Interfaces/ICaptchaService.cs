using TalkifySite.Domain.Enums.Captcha;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Captcha;
using Microsoft.AspNetCore.Http;

namespace TalkifySite.Application.Services.Interfaces;

public interface ICaptchaService
{
    #region Site

    /// <summary>The captcha to show on a form, or null when the admin turned it off for that form.</summary>
    Task<ClientCaptchaViewModel?> GetCaptchaBySectionAsync(CaptchaSection section);

    /// <summary>
    /// Checks a posted form. The captcha type always comes from the admin setting, never from the browser.
    /// </summary>
    Task<Result> VerifyAsync(CaptchaSection section, IFormCollection form);

    #endregion

    #region Admin

    Task<List<AdminSideCaptchaViewModel>> GetAllCaptchaAsync();

    Task<Result<AdminSideUpdateCaptchaViewModel>> FillModelForEditAsync(short id);

    Task<Result> UpdateCaptchaAsync(AdminSideUpdateCaptchaViewModel model);

    Task<AdminSideUpdateCaptchaSettingViewModel> FillSettingsForEditAsync();

    Task<Result> UpdateCaptchaSettingsAsync(AdminSideUpdateCaptchaSettingViewModel model);

    #endregion
}
