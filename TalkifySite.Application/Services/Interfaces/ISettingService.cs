using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Admin.SiteSetting;
using TalkifySite.Domain.ViewModels.Setting;

namespace TalkifySite.Application.Services.Interfaces;

public interface ISettingService
{
    Task<Result<AdminSiteSettingUpdateViewModel>> FillModelForUpdateAsync(short id);

    Task<Result> UpdateAsync(AdminSiteSettingUpdateViewModel model);

    Task<Result<string>> SiteLogoAsync();

    Task<Result<string>> SiteFavIconAsync();
    Task<Result<FooterSiteSettingUpdateViewModel>> GetFooterItems();

    Task<Result<string>> GetRules();

    /// <summary>What every page needs from the settings; read once per request.</summary>
    Task<SiteInfo> GetSiteAsync();
    Task<TalkifySite.Application.Extensions.InvoiceSeller> GetSellerAsync();
    Task<AdminTaxInfoViewModel> GetTaxInfoAsync();
    Task<Result> UpdateTaxInfoAsync(AdminTaxInfoViewModel model);
}

/// <param name="Favicon">The uploaded icon's file name, or null to keep the built-in one.</param>
public sealed record SiteInfo(string Name, string? Favicon, bool IsUserChatEnabled, string? Privacy);
