using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskjooSite.Domain.Models.Wallets;


namespace TaskjooSite.Data.Configurations.WalletConfigs;

public class WalletConfig:IEntityTypeConfiguration<Wallet>
{
    public void Configure(EntityTypeBuilder<Wallet> builder)
    {
        #region Key

        builder.HasKey(s => s.Id);

        #endregion

        #region Validation

        builder.Property(s => s.Description)
            .IsRequired()
            .HasMaxLength(600);
        
        builder.Property(s => s.RefId)
            .HasMaxLength(400);
        
        builder.Property(s => s.IP)
            .IsRequired()
            .HasMaxLength(20);
        builder.Property(s => s.OS)
            .IsRequired()
            .HasMaxLength(300);

        #endregion

        #region Relations
        
        builder.HasOne(s => s.Gateway)  
            .WithMany(s => s.WalletTransactions)
            .HasForeignKey(s => s.GatewayId);

        #endregion

    }
}