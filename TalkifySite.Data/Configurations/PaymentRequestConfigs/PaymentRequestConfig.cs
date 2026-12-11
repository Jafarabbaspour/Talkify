using TalkifySite.Domain.Models.PaymentRequest;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TalkifySite.Data.Configurations.PaymentRequestConfigs;

public class PaymentRequestConfig : IEntityTypeConfiguration<PaymentRequest>
{
    public void Configure(EntityTypeBuilder<PaymentRequest> builder)
    {
        #region Key

        builder.HasKey(s => s.Id);

        #endregion

        #region Validation

        builder.Property(s => s.Price)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(s => s.WalletPaymentAmount)
            .HasPrecision(18, 2);

        builder.Property(s => s.GatewayRequestPaymentResult)
            .HasColumnType("nvarchar(max)");

        builder.Property(s => s.GatewayCallbackResult)
            .HasColumnType("nvarchar(max)");

        builder.Property(s => s.GatewayVerifyResult)
            .HasColumnType("nvarchar(max)");

        builder.Property(s => s.CardNumber)
            .HasMaxLength(30);

        builder.Property(s => s.PaymentToken)
            .HasMaxLength(500);

        builder.Property(s => s.AdditionalData)
            .HasColumnType("nvarchar(max)");

        #endregion

        #region Indexes

        builder.HasIndex(s => s.WalletTransactionId)
            .IsUnique();

        #endregion

        #region Constraints

        builder.ToTable(t =>
        {

            t.HasCheckConstraint(
                "CK_PaymentRequest_Price",
                "[Price] >= 0"
            );

            t.HasCheckConstraint(
                "CK_PaymentRequest_WalletPaymentAmount",
                "[WalletPaymentAmount] IS NULL OR [WalletPaymentAmount] >= 0"
            );
        });

        #endregion

        #region Relations

        builder.HasOne(s => s.Wallet)
            .WithMany()
            .HasForeignKey(s => s.WalletId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.User)
            .WithMany()
            .HasForeignKey(s => s.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.Order)
            .WithMany()
            .HasForeignKey(s => s.OrderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.Gateway)
            .WithMany(s => s.PaymentRequests)
            .HasForeignKey(s => s.GatewayId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.WalletTransaction)
            .WithOne(s => s.PaymentRequest)
            .HasForeignKey<PaymentRequest>(s => s.WalletTransactionId)
            .OnDelete(DeleteBehavior.Restrict);

        #endregion
    }
}