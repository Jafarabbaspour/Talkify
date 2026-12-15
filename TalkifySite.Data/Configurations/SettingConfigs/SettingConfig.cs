using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MongoDB.Driver;
using TalkifySite.Domain.Models.Setting;

namespace TalkifySite.Data.Configurations.SiteSettingConfigs;

public class SettingConfig:IEntityTypeConfiguration<Setting>
{
    public void Configure(EntityTypeBuilder<Setting> builder)
    {
        #region Key

        builder.HasKey(u=> u.Id);

        #endregion

        #region Properties  

        builder.Property(u => u.SiteName).HasMaxLength(200).IsRequired();
        builder.Property(u => u.Favicon).HasMaxLength(50).IsRequired();
        builder.Property(u => u.Logo).HasMaxLength(50).IsRequired();
        builder.Property(u => u.Slogan).HasMaxLength(500);
        builder.Property(u => u.Copyright).HasMaxLength(1500).IsRequired();
        builder.Property(u => u.Rules).HasMaxLength(5000).IsRequired();
        builder.Property(u => u.MainPageImage).HasMaxLength(50);
        builder.Property(u => u.TaxPercent).HasPrecision(5, 2);

        #endregion
    }
}