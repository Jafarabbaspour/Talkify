using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TalkifySite.Domain.Models.Order;

namespace TalkifySite.Data.Configurations.OrderConfigs;

public class OrderConfig : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasKey(s => s.Id);

        builder.Property(s => s.TrackingCode).IsRequired().HasMaxLength(100);
        builder.Property(s => s.PlanTitle).IsRequired().HasMaxLength(200);
        builder.Property(s => s.LengthTitle).IsRequired().HasMaxLength(100);
        builder.Property(s => s.PlanPrice).HasPrecision(18, 2);
        builder.Property(s => s.DiscountAmount).HasPrecision(18, 2);
        builder.Property(s => s.FinalAmount).HasPrecision(18, 2);
        builder.Property(s => s.TaxPercent).HasPrecision(5, 2);
        builder.Property(s => s.TaxAmount).HasPrecision(18, 2);

        builder.HasIndex(s => s.TrackingCode).IsUnique();
        builder.HasIndex(s => new { s.UserId, s.CreatedDate });

        builder.ToTable(t => t.HasCheckConstraint("CK_Order_Amounts", "[PlanPrice] >= 0 AND [DiscountAmount] >= 0 AND [FinalAmount] >= 0 AND [TaxAmount] >= 0"));

        builder.HasOne(s => s.User).WithMany().HasForeignKey(s => s.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(s => s.PlanItem).WithMany().HasForeignKey(s => s.PlanItemId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(s => s.UserPlan).WithMany().HasForeignKey(s => s.UserPlanId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(s => s.DiscountCode).WithMany().HasForeignKey(s => s.DiscountCodeId).OnDelete(DeleteBehavior.Restrict);
    }
}
