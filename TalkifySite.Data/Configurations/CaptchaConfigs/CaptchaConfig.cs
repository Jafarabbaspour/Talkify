using TalkifySite.Domain.Models.Captcha;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TalkifySite.Data.Configurations.CaptchaConfigs;

public class CaptchaConfig : IEntityTypeConfiguration<Captcha>
{
    public void Configure(EntityTypeBuilder<Captcha> builder)
    {
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Title).HasMaxLength(300);
        builder.Property(s => s.SiteKey).HasMaxLength(500);
        builder.Property(s => s.SecretKey).HasMaxLength(500);

        builder.HasIndex(s => s.CaptchaType).IsUnique();
    }
}

public class CaptchaSettingConfig : IEntityTypeConfiguration<CaptchaSetting>
{
    public void Configure(EntityTypeBuilder<CaptchaSetting> builder)
    {
        builder.HasKey(s => s.Id);

        builder.HasIndex(s => s.CaptchaSection).IsUnique();
    }
}
