using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TalkifySite.Domain.Models.Wallet;

namespace TalkifySite.Data.Configurations.WalletConfigs;

public class WalletConfig : IEntityTypeConfiguration<Wallet>
{
    public void Configure(EntityTypeBuilder<Wallet> builder)
    {
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Balance).HasPrecision(18, 2).IsRequired();

        // one wallet per user
        builder.HasIndex(s => s.UserId).IsUnique();

        builder.ToTable(t => t.HasCheckConstraint("CK_Wallet_Balance_NotNegative", "Balance >= 0"));

        builder.HasOne(s => s.User)
            .WithOne()
            .HasForeignKey<Wallet>(s => s.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(s => s.Transactions)
            .WithOne(s => s.Wallet)
            .HasForeignKey(s => s.WalletId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
