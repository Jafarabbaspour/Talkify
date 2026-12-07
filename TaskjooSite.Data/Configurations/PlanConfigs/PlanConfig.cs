using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskjooSite.Domain.Models.Plan;

namespace TaskjooSite.Data.Configurations.PlanConfigs;

public class PlanConfig : IEntityTypeConfiguration<Plan>
{
    public void Configure(EntityTypeBuilder<Plan> builder)
    {
        #region Key

        builder.HasKey(x => x.Id);

        #endregion

        #region Validations

        builder.Property(x=>x.Title)
            .HasMaxLength(600)
            .IsRequired();
     
        #endregion

        #region Relations

        builder.HasMany(x => x.PlanItems)
            .WithOne(x => x.Plan)
            .HasForeignKey(x => x.PlanId);
        
        builder.HasMany(x => x.DiscountPlanMappings)
            .WithOne(x => x.Plan)
            .HasForeignKey(x => x.PlanId);

        #endregion
    }
}