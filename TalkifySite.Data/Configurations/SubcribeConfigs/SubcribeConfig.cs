using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TalkifySite.Domain.Models.SocialMedia;
using TalkifySite.Domain.Models.Subscribe;
using TalkifySite.Domain.Models.TargetAudience;

namespace TalkifySite.Data.Configurations.SocialMediaConfigs;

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