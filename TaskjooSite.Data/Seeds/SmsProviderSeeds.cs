using GemShell.Domain.Enums.SmsProvider;
using TaskjooSite.Data.Statics;
using TaskjooSite.Domain.Models.SmsProvider;

namespace TaskjooSite.Data.Seeds;

public static class SmsProviderSeeds
{
    public static List<SmsProvider> SmsProviders { get; } =
    [
        new()
        {
            Id = 1,
            Title="پار گرین",
            ApiKey = "6AC5E403-C244-49B9-A497-E0436649FBBB",
            SmsProviderType = SmsProviderType.ParsGreen,
            IsDefault = true,
            CreatedDate = SeedStaticDateTime.Date
         
        }
    ];
}