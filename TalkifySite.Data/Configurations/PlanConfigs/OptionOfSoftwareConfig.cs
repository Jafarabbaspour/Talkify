using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TalkifySite.Domain.Models.Plan;

namespace TalkifySite.Data.Configurations.PlanConfigs;

public class OptionOfSoftwareConfig : IEntityTypeConfiguration<OptionOfSoftware>
{
    public void Configure(EntityTypeBuilder<OptionOfSoftware> builder)
    {
        #region Key

        builder.HasKey(x => x.Id);

        #endregion

        #region Validations

        builder.Property(x=>x.Name)
            .HasMaxLength(50)
            .IsRequired();
        builder.Property(x=>x.AdditionalInfo)
            .HasMaxLength(10000);
        builder.Property(x=>x.ShortDescription)
            .HasMaxLength(10000);
        
        #endregion

        #region Relations

        builder.HasMany(x => x.PlanItemOptionOfSoftwareMappings)
            .WithOne(x => x.OptionOfSoftware)
            .HasForeignKey(x => x.OptionId);

        #endregion
    }
}