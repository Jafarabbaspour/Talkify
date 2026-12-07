using TaskjooSite.Domain.Shared;
using TaskjooSite.Domain.ViewModels.Admin.SiteSetting;

namespace TaskjooSite.Application.Services.Interfaces;

public interface ISettingService
{
    Task<Result<AdminSiteSettingUpdateViewModel>> FillModelForUpdateAsync(short id);

    Task<Result> UpdateAsync(AdminSiteSettingUpdateViewModel model);

    Task<Result<string>> SiteLogoAsync();

    Task<Result<string>> SiteFavIconAsync();
    Task<Result<FooterSiteSettingUpdateViewModel>> GetFooterItems();

    Task<Result<string>> GetRules();
}