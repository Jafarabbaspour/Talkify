using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TalkifySite.Domain.Models.SocialMedia;
using TalkifySite.Domain.Models.Subscribe;

namespace TalkifySite.Data.Configurations.TargetAudienceConfigs;

public class SubscribeConfig:IEntityTypeConfiguration<Subscribe>
{
    public void Configure(EntityTypeBuilder<Subscribe> builder)
    {
        #region Key

        builder.HasKey(u => u.Id);

        #endregion

        #region Property

        builder.Property(u => u.Email).IsRequired().HasMaxLength(200);

        #endregion
    }
}