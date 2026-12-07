using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskjooSite.Domain.Models.About;

namespace TaskjooSite.Data.Configurations.AboutConfigs;

public class AboutConfig : IEntityTypeConfiguration<About>
{
    public void Configure(EntityTypeBuilder<About> builder)
    {
        #region Key

        builder.Property(x => x.Id);

        #endregion

        #region Property
        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(400);

        builder.Property(x => x.Video)
            .HasMaxLength(100);
        
        builder.Property(x => x.Image)
            .HasMaxLength(100);

        builder.Property(x => x.Text)
            .IsRequired()
            .HasMaxLength(10000);

        builder.Property(x => x.TextForFooter)
            .HasMaxLength(1000);

        #endregion
    }
}