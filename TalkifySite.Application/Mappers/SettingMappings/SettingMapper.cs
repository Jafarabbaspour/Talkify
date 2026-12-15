using TalkifySite.Domain.Models.Setting;
using TalkifySite.Domain.ViewModels.Admin.SiteSetting;

namespace TalkifySite.Application.Mappers.SettingMappings;

public static class SettingMapper
{
    public static AdminSiteSettingUpdateViewModel MapAdminSettingUpdateViewModel(this Setting model) =>
        new()
        {
          Copyright = model.Copyright,
          FaviconName = model.Favicon,
          CountOfCustomers = model.CountOfCustomers,
          MainPageImageName = model.MainPageImage,
          SiteName = model.SiteName,
          Rules = model.Rules,
          Privacy = model.Privacy,
          IsUserChatEnabled = model.IsUserChatEnabled,
          Slogan = model.Slogan,
          TaxPercent = model.TaxPercent,
          LogoName = model.Logo,
          FooterLogoName  = model.FooterLogo,
        };


    public static void MapAdminSetting(this Setting siteSetting, AdminSiteSettingUpdateViewModel model)
    {
        siteSetting.Copyright = model.Copyright;
        siteSetting.Favicon = model.FaviconName;
        siteSetting.CountOfCustomers = model.CountOfCustomers;
        siteSetting.MainPageImage = model.MainPageImageName;
        siteSetting.SiteName = model.SiteName;
        siteSetting.Rules = model.Rules;
        siteSetting.Privacy = model.Privacy;
        siteSetting.IsUserChatEnabled = model.IsUserChatEnabled;
        siteSetting.Slogan = model.Slogan;
        siteSetting.TaxPercent = model.TaxPercent;
        siteSetting.Logo = model.LogoName;
        siteSetting.FooterLogo = model.FooterLogoName;
    }
    public static FooterSiteSettingUpdateViewModel MapFooterSetting(this Setting model)=>
        new()
        {
            Copyright = model.Copyright,
            SiteName = model.SiteName,
            Rules = model.Rules,
            Slogan = model.Slogan,
            FooterLogoName  = model.FooterLogo,
        };
}