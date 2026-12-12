using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TalkifySite.Domain.Models.User;

namespace TalkifySite.Data.Configurations.UserConfigs
{
    public class UserConfig : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            #region Key

            builder.HasKey(x => x.Id);

            #endregion

            #region Validations

            builder.Property(x => x.FirstName)
                .HasMaxLength(50)
                .IsRequired(false);

            builder.Property(x => x.LastName)
                .HasMaxLength(50)
                .IsRequired(false);

            builder.Property(x => x.Password)
                .HasMaxLength(500)
                .IsRequired(false);

            builder.HasIndex(x => x.Mobile).IsUnique().HasFilter("[IsDeleted] = 0");

            builder.Property(x => x.Mobile)
                .HasMaxLength(11)
                .IsRequired();

            builder.Property(x => x.IsActive)
                .IsRequired();
            
            builder.Property(x => x.ActiveCode)
                .HasMaxLength(50)
                .IsRequired(false);

            builder.Property(x => x.ActiveCodeExpireTime)
                .IsRequired(false);

            builder.Property(x => x.AvatarImageName)
                .HasMaxLength(50)
                .IsRequired(false);

            #endregion

            #region Relation

            
            builder.HasMany(x => x.DiscountUserMappings)
                .WithOne(x => x.User)
                .HasForeignKey(x => x.UserId);

            #endregion
        }
    }
}
