using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskjooSite.Domain.Models.JobOpportunities;
using TaskjooSite.Domain.Models.License;

namespace TaskjooSite.Data.Configurations.JobConfigs;

public class LicenseConfig : IEntityTypeConfiguration<License>
{
    public void Configure(EntityTypeBuilder<License> builder)
    {
        #region Key

        builder.HasKey(x => x.Id);

        #endregion

        #region Validations

        builder.Property(x => x.Title)
            .HasMaxLength(300)
            .IsRequired();      
        
        builder.Property(x => x.Image)
            .HasMaxLength(50)
            .IsRequired();
        
        builder.Property(x => x.Url)
            .IsRequired();
        
        #endregion

    }
}