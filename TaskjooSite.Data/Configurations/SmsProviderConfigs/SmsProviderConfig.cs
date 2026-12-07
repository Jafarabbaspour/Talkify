using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskjooSite.Domain.Models.SmsProvider;

namespace  TaskjooSite.Data.Configurations.smsProviderConfigs;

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

        #endregion

    }
}