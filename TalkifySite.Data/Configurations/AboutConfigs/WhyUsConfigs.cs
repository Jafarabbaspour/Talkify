using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TalkifySite.Domain.Models.About;

namespace TalkifySite.Data.Configurations.AboutConfigs;

public class WhyUsConfig : IEntityTypeConfiguration<WhyUs>
{
    public void Configure(EntityTypeBuilder<WhyUs> builder)
    {
        #region Key

        builder.Property(x => x.Id);

        #endregion

        #region Property
        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(400);
        
        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(1500);

        
        builder.Property(x => x.Image)
            .HasMaxLength(100);
        
        #endregion
    }
}