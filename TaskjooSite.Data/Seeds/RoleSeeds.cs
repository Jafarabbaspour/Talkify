using TaskjooSite;
using TaskjooSite.Data.Statics;
using TaskjooSite.Domain.Models.Role;

namespace TaskjooSite.Infra.Data.Seeds;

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