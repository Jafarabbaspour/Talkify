using TalkifySite.Domain.Models.Wallet;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TalkifySite.Data.Configurations.WalletConfigs;

public class WalletTransactionConfig : IEntityTypeConfiguration<WalletTransaction>
{
    public void Configure(EntityTypeBuilder<WalletTransaction> builder)
    {
        #region Key

        builder.HasKey(s => s.Id);

        #endregion

        #region Validation

        builder.Property(s => s.Price)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(s => s.BalanceBefore)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(s => s.BalanceAfter)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(s => s.TrackingCode)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(s => s.Description)
            .HasMaxLength(600);

        builder.Property(s => s.IP)
            .HasMaxLength(50);
        

        #endregion

        #region Indexes

        builder.HasIndex(s => s.TrackingCode)
            .IsUnique();

        #endregion

        #region Constraints

        // a bank callback and an admin must not both move money for one transaction: the second save fails
        builder.Property(x => x.Status).IsConcurrencyToken();

        builder.ToTable(t =>
        {

            t.HasCheckConstraint(
                "CK_WalletTransaction_Price",
                "[Price] > 0"
            );
        });

        #endregion

        #region Relations

        builder.HasOne(s => s.Wallet)
            .WithMany(s => s.Transactions)
            .HasForeignKey(s => s.WalletId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.User)
            .WithMany()
            .HasForeignKey(s => s.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.Order)
            .WithMany(s => s.WalletTransactions)
            .HasForeignKey(s => s.OrderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.AdminUser)
            .WithMany()
            .HasForeignKey(s => s.AdminUserId)
            .OnDelete(DeleteBehavior.Restrict);
        

        #endregion
    }
}