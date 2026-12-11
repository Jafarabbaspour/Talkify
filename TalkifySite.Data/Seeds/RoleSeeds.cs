using TalkifySite;
using TalkifySite.Data.Statics;
using TalkifySite.Domain.Models.Role;

namespace TalkifySite.Infra.Data.Seeds;

public static class RoleSeeds
{
    public static List<Role> Roles =
    [
        new()
        {
            Id = 1,
            Name = "ادمین",
            CreatedDate = SeedStaticDateTime.Date,
            IsDeleted = false
        }
    ];
}