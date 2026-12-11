using TalkifySite.Data.Statics;
using TalkifySite.Domain.Models.Setting;

namespace TalkifySite.Data.Seeds;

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