using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TalkifySite.Domain.Models.User;

namespace TalkifySite.Data.Configurations.UserConfigs;

public class UserPreferenceConfig : IEntityTypeConfiguration<UserPreference>
{
    public void Configure(EntityTypeBuilder<UserPreference> builder)
    {
        #region Key

        builder.HasKey(x => x.Id);

        #endregion

        #region Properties

        builder.Property(x => x.TimeZone)
            .HasMaxLength(40)
            .IsRequired();

        // one row per user
        builder.HasIndex(x => x.UserId)
            .IsUnique();

        #endregion

        #region Relations

        builder
            .HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId);

        #endregion
    }
}
