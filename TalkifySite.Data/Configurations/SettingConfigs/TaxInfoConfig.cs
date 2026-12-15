using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TalkifySite.Domain.Models.Setting;

namespace TalkifySite.Data.Configurations.SiteSettingConfigs;

public class TaxInfoConfig : IEntityTypeConfiguration<TaxInfo>
{
    public void Configure(EntityTypeBuilder<TaxInfo> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(200);
        builder.Property(x => x.Phone).HasMaxLength(20);
        builder.Property(x => x.NationalId).HasMaxLength(11);
        builder.Property(x => x.EconomicCode).HasMaxLength(20);
        builder.Property(x => x.RegistrationNumber).HasMaxLength(20);
        builder.Property(x => x.Address).HasMaxLength(500);
        builder.Property(x => x.PostalCode).HasMaxLength(10);
        builder.Property(x => x.TaxNumber).HasMaxLength(30);
    }
}
