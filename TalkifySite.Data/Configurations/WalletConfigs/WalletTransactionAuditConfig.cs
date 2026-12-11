using TalkifySite.Domain.Models.Wallet;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TalkifySite.Data.Configurations.WalletConfigs;

public class WalletTransactionAuditConfig : IEntityTypeConfiguration<WalletTransactionAudit>
{
    public void Configure(EntityTypeBuilder<WalletTransactionAudit> builder)
    {
        #region Key

        builder.HasKey(s => s.Id);

        #endregion

        #region Validation

        builder.Property(s => s.Description)
            .IsRequired()
            .HasMaxLength(600);

        builder.Property(s => s.IP)
            .HasMaxLength(50);

        builder.Property(s => s.UserAgent)
            .HasMaxLength(500);

        builder.Property(s => s.BalanceBefore)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(s => s.BalanceAfter)
            .HasPrecision(18, 2)
            .IsRequired();

        #endregion

        #region Relations

        builder.HasOne(s => s.WalletTransaction)
            .WithMany(s => s.Audits)
            .HasForeignKey(s => s.WalletTransactionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.AdminUser)
            .WithMany()
            .HasForeignKey(s => s.AdminUserId)
            .OnDelete(DeleteBehavior.Restrict);

        #endregion
    }
}