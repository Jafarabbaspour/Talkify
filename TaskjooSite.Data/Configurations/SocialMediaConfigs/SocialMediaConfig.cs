using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskjooSite.Domain.Models.SocialMedia;

namespace TaskjooSite.Data.Configurations.SocialMediaConfigs;

public class SocialMediaConfig:IEntityTypeConfiguration<SocialMedia>
{
    public void Configure(EntityTypeBuilder<SocialMedia> builder)
    {
        #region Key

        builder.HasKey(u => u.Id);

        #endregion

        #region Property

        builder.Property(u => u.Url).IsRequired().HasMaxLength(250);
        builder.Property(u => u.IconName).IsRequired().HasMaxLength(250);

        #endregion
    }
}