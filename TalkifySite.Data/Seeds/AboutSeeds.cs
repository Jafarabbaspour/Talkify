
using TalkifySite;
using TalkifySite.Data.Statics;
using TalkifySite.Domain.Models.About;

namespace TalkifySite.Data.Seeds;

public static class AboutSeeds
{
    public static List<About> AboutUs { get; } =    
        new()
        {
            new()
            {
                Id = 1,
                Title = "تاکیفای",
                CreatedDate = SeedStaticDateTime.Date,
                Text = "nothing",
                Image = null,
                Video = null,
                TextForFooter = string.Empty,
                IsDeleted = false,
                
                
            }
        };
}   