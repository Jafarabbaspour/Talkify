using TalkifySite.Application.Extensions;
using TalkifySite.Application.Mappers.SettingMappings;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Application.Statics;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Admin.SiteSetting;

namespace TalkifySite.Application.Services.Implementations;

public class SettingService(ISettingRepository settingRepository) : ISettingService
{
    private SiteInfo? _site;

    public async Task<SiteInfo> GetSiteAsync()
    {
        if (_site is not null) return _site;

        var setting = await settingRepository.GetByIdAsync(1);
        // "Default" and default-*.* are the seed placeholders
        return _site = new SiteInfo(
            string.IsNullOrWhiteSpace(setting?.SiteName) || setting.SiteName == "Default" ? "تاکیفای" : setting.SiteName,
            setting?.Favicon?.EndsWith(".ico", StringComparison.OrdinalIgnoreCase) == true ? setting.Favicon : null,
            setting?.IsUserChatEnabled ?? true,
            string.IsNullOrWhiteSpace(setting?.Privacy) ? null : setting.Privacy);
    }

    #region FillModelForUpdateASync

    public async Task<Result<AdminSiteSettingUpdateViewModel>> FillModelForUpdateAsync(short id)
    {
        if (id < 1)
            return Result.Failure<AdminSiteSettingUpdateViewModel>(ErrorMessages.BadRequestError);

        var siteSetting = await settingRepository.GetByIdAsync(1);

        if (siteSetting is null)
            return Result.Failure<AdminSiteSettingUpdateViewModel>(ErrorMessages.NullValue);

        return siteSetting.MapAdminSettingUpdateViewModel();
    }

    #endregion

    #region UpdateAsync

    public async Task<Result> UpdateAsync(AdminSiteSettingUpdateViewModel model)
    {
        var siteSetting = await settingRepository.GetByIdAsync(1);

        if (siteSetting is null)
            return Result.Failure(ErrorMessages.NullValue);

        if (model.LogoFile is not null)
        {
            if (!model.LogoFile.IsImage())
                return Result.Failure(ErrorMessages.FileFormatError);
            var imagName = await model.LogoFile.AddImageToServer(FilePaths.SiteSettings, checkImageFormat: false,
                deleteFileName: siteSetting.Logo);
            model.LogoName = imagName.Value;
        }

        if (model.FooterLogoFile is not null)
        {
            if (!model.FooterLogoFile.IsImage())
                return Result.Failure(ErrorMessages.FileFormatError);
            var imagName = await model.FooterLogoFile.AddImageToServer(FilePaths.SiteSettings, checkImageFormat: false,
                deleteFileName: siteSetting.FooterLogo);
            model.FooterLogoName = imagName.Value;
        }

        if (model.FaviconFile is not null)
        {
            if (!model.FaviconFile.IsIcon())
                return Result.Failure(ErrorMessages.FileFormatError);
            var favIconName =
                await model.FaviconFile.AddIconToServer(FilePaths.SiteSettings, deleteFileName: siteSetting.Favicon);
            model.FaviconName = favIconName.Value;
        }

        if (model.MainPageImageFile is not null)
        {
            if (!model.MainPageImageFile.IsImage())
                return Result.Failure(ErrorMessages.FileFormatError);
            var jonListImageName = await model.MainPageImageFile.AddImageToServer(FilePaths.SiteSettings,
                checkImageFormat: false, deleteFileName: siteSetting.MainPageImage);
            model.MainPageImageName = jonListImageName.Value;
        }

        siteSetting.MapAdminSetting(model);

        settingRepository.Update(siteSetting);
        await settingRepository.SaveChangesAsync();

        return Result.Success(SuccessMessages.UpdateSuccessfullyDone);
    }

    #endregion

    #region SiteLogo

    public async Task<Result<string>> SiteLogoAsync()
    {
        var siteSetting = await settingRepository.GetByIdAsync(1);

        if (siteSetting is null)
            return Result.Failure<string>(ErrorMessages.NullValue);

        return siteSetting.Logo;
    }

    public async Task<Result<string>> SiteFavIconAsync()
    {
        var siteSetting = await settingRepository.GetByIdAsync(1);

        if (siteSetting is null)
            return Result.Failure<string>(ErrorMessages.NullValue);

        return siteSetting.Favicon;
    }

    public async Task<Result<FooterSiteSettingUpdateViewModel>> GetFooterItems()
    {
        var siteSetting = await settingRepository.GetByIdAsync(1);

        if (siteSetting is null)
            return Result.Failure<FooterSiteSettingUpdateViewModel>(ErrorMessages.NullValue);

        return siteSetting.MapFooterSetting();
    }

    public async Task<Result<string>> GetRules()
    {
        var siteSetting = await settingRepository.GetByIdAsync(1);

        if (siteSetting is null)
            return Result.Failure<string>(ErrorMessages.NullValue);

        return siteSetting.Rules;
    }

    #endregion
}