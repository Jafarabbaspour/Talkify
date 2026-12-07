using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskjooSite.Domain.Models.JobOpportunities;

namespace TaskjooSite.Data.Configurations.JobConfigs;

public class JobFormConfig : IEntityTypeConfiguration<JobForm>
{
    public void Configure(EntityTypeBuilder<JobForm> builder)
    {
        #region Key

        builder.HasKey(x => x.Id);

        #endregion

        #region Validations

        builder.Property(x => x.Name)
            .HasMaxLength(300)
            .IsRequired();    
        builder.Property(x => x.PhoneNumber)
            .HasMaxLength(20)
            .IsRequired();    
        builder.Property(x => x.Description)
            .HasMaxLength(500)
            .IsRequired();    

        #endregion
    }
}