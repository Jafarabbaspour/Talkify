using TalkifySite.Domain.Models.PaymentGateway;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TalkifySite.Data.Configurations.PaymentGatewayConfigs;

public class PaymentGatewayConfig : IEntityTypeConfiguration<PaymentGateway>
{
    public void Configure(EntityTypeBuilder<PaymentGateway> builder)
    {
        #region Key

        builder.HasKey(s => s.Id);

        #endregion

        #region Validation

        builder.Property(s => s.Title)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(s => s.MerchantId)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(s => s.TerminalId)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(s => s.AdditionalData)
            .HasColumnType("nvarchar(max)");

        builder.Property(s => s.Image)
            .HasMaxLength(500);

        #endregion

        #region Relations

        builder.HasMany(s => s.PaymentRequests)
            .WithOne(s => s.Gateway)
            .HasForeignKey(s => s.GatewayId)
            .OnDelete(DeleteBehavior.Restrict);

        #endregion
    }
}