using TalkifySite.Data.Statics;
using TalkifySite.Domain.Enums.Captcha;
using TalkifySite.Domain.Models.Captcha;

namespace TalkifySite.Data.Seeds;

public static class CaptchaSeeds
{
    // no keys here: the admin enters them in the panel and then activates the row
    public static List<Captcha> CaptchaList { get; } =
    [
        Provider(1, CaptchaType.ARCaptcha, "ar captcha"),
        Provider(2, CaptchaType.GoogleRecaptchaV2, "google recaptcha 2"),
        Provider(3, CaptchaType.GoogleRecaptchaV3, "google recaptcha 3")
    ];

    // math captcha needs no keys, so every form is protected from the first run
    public static List<CaptchaSetting> CaptchaSettingList { get; } =
    [
        Setting(1, CaptchaSection.Login),
        Setting(2, CaptchaSection.Register),
        Setting(3, CaptchaSection.Ticket),
        Setting(4, CaptchaSection.ContactUs),
        Setting(5, CaptchaSection.Webinar),
        Setting(6, CaptchaSection.JobApplication),
        Setting(7, CaptchaSection.ApiRequest)
    ];

    private static Captcha Provider(short id, CaptchaType type, string title) => new()
    {
        Id = id, CaptchaType = type, Title = title, IsActive = false, CreatedDate = SeedStaticDateTime.Date
    };

    private static CaptchaSetting Setting(short id, CaptchaSection section) => new()
    {
        Id = id, CaptchaSection = section, CaptchaType = CaptchaType.MathCaptcha, CreatedDate = SeedStaticDateTime.Date
    };
}
