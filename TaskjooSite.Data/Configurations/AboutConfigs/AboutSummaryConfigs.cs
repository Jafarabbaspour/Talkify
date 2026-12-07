using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskjooSite.Domain.Models.About;

namespace TaskjooSite.Data.Configurations.AboutConfigs;

public class AboutSummaryConfig : IEntityTypeConfiguration<AboutSummary>
{
    public void Configure(EntityTypeBuilder<AboutSummary> builder)
    {
        #region Key

        builder.Property(x => x.Id);

        #endregion

        #region Property
        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(400);
        
        builder.Property(x => x.Image)
            .HasMaxLength(100);
        
        #endregion
    }
}