using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TalkifySite.Domain.Models.Discount;
using TalkifySite.Domain.Models.Plan;

namespace TalkifySite.Data.Configurations.DiscountConfigs;

public class DiscountConfig : IEntityTypeConfiguration<Discount>
{
    public void Configure(EntityTypeBuilder<Discount> builder)
    {
        #region Key

        builder.HasKey(x => x.Id);

        #endregion

        #region Validations

        builder.Property(x=>x.Title).HasMaxLength(200);
        builder.Property(x=>x.Code).HasMaxLength(30);
     
        #endregion

        #region Relations

        builder.HasMany(x => x.DiscountUserMappings)
            .WithOne(x => x.Discount)
            .HasForeignKey(x => x.DiscountId);
        
        builder.HasMany(x => x.DiscountPlanMappings)
            .WithOne(x => x.Discount)
            .HasForeignKey(x => x.DiscountId);
        
        builder.HasMany(x => x.DiscountPlanItemMappings)
            .WithOne(x => x.Discount)
            .HasForeignKey(x => x.DiscountId);

        #endregion
    }
}