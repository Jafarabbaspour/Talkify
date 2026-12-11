using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TalkifySite.Domain.Models.Plan;

namespace TalkifySite.Data.Configurations.PlanConfigs;

public class PlanItemConfig : IEntityTypeConfiguration<PlanItem>
{
    public void Configure(EntityTypeBuilder<PlanItem> builder)
    {
        #region Key

        builder.HasKey(x => x.Id);

        #endregion

        #region Validations

        builder.Property(x=>x.AllocatedSpace)
            .HasMaxLength(50)
            .IsRequired();
        builder.Property(x=>x.AdditionalInfo)
            .HasMaxLength(10000)
            .IsRequired();
     
        #endregion

        #region Relations

        builder.HasMany(x => x.OptionsOfItem)
            .WithOne(x => x.PlanItem)
            .HasForeignKey(x => x.PlanItemId);
        
        builder.HasMany(x => x.DiscountPlanItemMappings)
            .WithOne(x => x.PlanItem)
            .HasForeignKey(x => x.PlanItemId);

        #endregion
    }
}