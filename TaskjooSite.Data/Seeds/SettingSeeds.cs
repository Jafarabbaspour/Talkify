using TaskjooSite.Data.Statics;
using TaskjooSite.Domain.Models.Setting;

namespace TaskjooSite.Data.Seeds;

public static class SiteSettingSeeds
{
    public static List<Setting> SiteSettings { get; } =
    [
        new()
        {
            Id = 1,
            Favicon = "default-jobListImage.jpg",
            Logo = "default-jobListImage.jpg",
            FooterLogo = "default-jobListImage.jpg",
            CreatedDate = SeedStaticDateTime.Date,
            Copyright = "copyright",
            Rules = "Rules",
            SiteName = "Default",
            CountOfCustomers = 2,
        }
    ];
}