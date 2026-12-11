using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TalkifySite.Domain.Models.Plan;

namespace TalkifySite.Data.Configurations.PlanConfigs;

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

        builder.Property(x=>x.ShortDescription)
            .HasMaxLength(300);

        builder.Property(x=>x.Highlights)
            .HasMaxLength(2000);
     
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