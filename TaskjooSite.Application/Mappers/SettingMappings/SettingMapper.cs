using TaskjooSite.Domain.Models.Setting;
using TaskjooSite.Domain.ViewModels.Admin.SiteSetting;

namespace TaskjooSite.Application.Mappers.SettingMappings;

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
          Slogan = model.Slogan,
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
        siteSetting.Slogan = model.Slogan;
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