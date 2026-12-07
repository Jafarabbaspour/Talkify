using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskjooSite.Domain.Models.JobOpportunities;

namespace TaskjooSite.Data.Configurations.JobConfigs;

public class JobConfig : IEntityTypeConfiguration<JobOpportunity>
{
    public void Configure(EntityTypeBuilder<JobOpportunity> builder)
    {
        #region Key

        builder.HasKey(x => x.Id);

        #endregion

        #region Validations

        builder.Property(x => x.Title)
            .HasMaxLength(300)
            .IsRequired();      
        
        builder.Property(x => x.Slug)
            .HasMaxLength(300)
            .IsRequired();
        
        builder.Property(x => x.Description)
            .IsRequired();
        

        #endregion
        
        #region Relations

        builder.HasMany(x => x.JobForms)
            .WithOne(x => x.JobOpportunity)
            .HasForeignKey(x => x.JobOpportunityId);
        
        #endregion

    }
}