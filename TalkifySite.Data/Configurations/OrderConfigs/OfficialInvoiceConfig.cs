using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TalkifySite.Domain.Models.Order;

namespace TalkifySite.Data.Configurations.OrderConfigs;

public class OfficialInvoiceConfig : IEntityTypeConfiguration<OfficialInvoice>
{
    public void Configure(EntityTypeBuilder<OfficialInvoice> builder)
    {
        builder.HasKey(s => s.Id);
        builder.Property(s => s.TaxPercent).HasPrecision(5, 2);
        builder.Property(s => s.Amount).HasPrecision(18, 2);

        // one request per purchase
        builder.HasIndex(s => s.OrderId).IsUnique();
        // never two invoices with one number (EF skips the rows that have none yet)
        builder.HasIndex(s => s.Number).IsUnique();
        builder.ToTable(t => t.HasCheckConstraint("CK_OfficialInvoice_Amount", "[Amount] >= 0"));

        builder.HasOne(s => s.User).WithMany().HasForeignKey(s => s.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(s => s.Order).WithMany().HasForeignKey(s => s.OrderId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(s => s.WalletTransaction).WithMany().HasForeignKey(s => s.WalletTransactionId).OnDelete(DeleteBehavior.Restrict);
    }
}
