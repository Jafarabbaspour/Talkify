using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TalkifySite.Domain.Models.SmsProvider;

namespace  TalkifySite.Data.Configurations.smsProviderConfigs;

public class SmsProviderConfig : IEntityTypeConfiguration<SmsProvider>
{
    public void Configure(EntityTypeBuilder<SmsProvider> builder)
    {
        #region Key

        builder.HasKey(s => s.Id);

        #endregion

        #region Validation

        builder.Property(s => s.Title).HasMaxLength(200);
        builder.Property(s => s.ApiKey).HasMaxLength(500);
        builder.Property(s => s.UserName).HasMaxLength(100);
        builder.Property(s => s.SenderNumber).HasMaxLength(20);
        builder.Property(s => s.OtpTemplate).HasMaxLength(100);

        #endregion

    }
}