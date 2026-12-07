using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskjooSite.Domain.Models.SocialMedia;
using TaskjooSite.Domain.Models.Subscribe;
using TaskjooSite.Domain.Models.TargetAudience;

namespace TaskjooSite.Data.Configurations.SocialMediaConfigs;

public class TargetAudienceConfig:IEntityTypeConfiguration<TargetAudience>
{
    public void Configure(EntityTypeBuilder<TargetAudience> builder)
    {
        #region Key

        builder.HasKey(u => u.Id);

        #endregion

        #region Property

        builder.Property(u => u.Title).IsRequired().HasMaxLength(200);
        builder.Property(u => u.Image).IsRequired().HasMaxLength(50);
        builder.Property(u => u.ShortDescription).IsRequired().HasMaxLength(500);
        builder.Property(u => u.Description).HasMaxLength(10000);

        #endregion
    }
}