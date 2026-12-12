using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TalkifySite.Domain.Models.JobOpportunities;

namespace TalkifySite.Data.Configurations.JobConfigs;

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

        // one live application per job and phone number
        builder.HasIndex(x => new { x.JobOpportunityId, x.PhoneNumber }).IsUnique().HasFilter("[IsDeleted] = 0");
    }
}