
using TaskjooSite;
using TaskjooSite.Data.Statics;
using TaskjooSite.Domain.Models.About;

namespace TaskjooSite.Data.Seeds;

public static class AboutSeeds
{
    public static List<About> AboutUs { get; } =    
        new()
        {
            new()
            {
                Id = 1,
                Title = "تسکجو",
                CreatedDate = SeedStaticDateTime.Date,
                Text = "nothing",
                Image = null,
                Video = null,
                TextForFooter = string.Empty,
                IsDeleted = false,
                
                
            }
        };
}   