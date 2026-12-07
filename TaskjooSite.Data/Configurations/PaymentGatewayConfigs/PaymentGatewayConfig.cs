using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskjooSite.Domain.Models.PaymentGateway;

namespace TaskjooSite.Data.Configurations.PaymentGatewayConfigs;

public class PaymentGatewayConfig:IEntityTypeConfiguration<PaymentGateway>
{
    public void Configure(EntityTypeBuilder<PaymentGateway> builder)
    {
        #region Key

        builder.HasKey(s => s.Id);

        #endregion

        #region Validation

        builder.Property(s => s.Title).HasMaxLength(200);
        builder.Property(s => s.MerchantId).HasMaxLength(100);
        builder.Property(s => s.TerminalId).HasMaxLength(100);
        builder.Property(s => s.AdditionalData).HasMaxLength(700);
        builder.Property(s => s.Image).HasMaxLength(50);

        #endregion

    }
}