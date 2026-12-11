using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TalkifySite.Domain.Models.JobOpportunities;
using TalkifySite.Domain.Models.License;

namespace TalkifySite.Data.Configurations.JobConfigs;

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