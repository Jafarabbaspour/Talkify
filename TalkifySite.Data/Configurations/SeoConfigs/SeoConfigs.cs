using TalkifySite.Data.Seeds;
using TalkifySite.Domain.Models.Seo;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TalkifySite.Data.Configurations.SeoConfigs;

public class SeoSettingConfig : IEntityTypeConfiguration<SeoSetting>
{
    public void Configure(EntityTypeBuilder<SeoSetting> builder)
    {
        builder.ToTable("SeoSettings");

        // long free text stays nvarchar(max); everything else gets a short length
        string[] longText =
        [
            nameof(SeoSetting.CustomStructuredData), nameof(SeoSetting.RobotsTxt),
            nameof(SeoSetting.SitemapExcludedPaths), nameof(SeoSetting.OtherVerifications),
            nameof(SeoSetting.OpeningHours)
        ];

        foreach (var property in typeof(SeoSetting).GetProperties()
                     .Where(x => x.PropertyType == typeof(string) && !longText.Contains(x.Name)))
            builder.Property(property.Name).HasMaxLength(600);

        builder.HasData(SeoSeeds.Setting);
    }
}

public class SeoPageConfig : IEntityTypeConfiguration<SeoPage>
{
    public void Configure(EntityTypeBuilder<SeoPage> builder)
    {
        builder.ToTable("SeoPages");
        builder.Property(x => x.Path).HasMaxLength(450).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.CustomSlug).HasMaxLength(450);
        builder.Property(x => x.Title).HasMaxLength(200);
        builder.Property(x => x.Description).HasMaxLength(500);
        builder.Property(x => x.Keywords).HasMaxLength(500);
        builder.Property(x => x.CanonicalUrl).HasMaxLength(600);
        builder.Property(x => x.OgTitle).HasMaxLength(200);
        builder.Property(x => x.OgDescription).HasMaxLength(500);
        builder.Property(x => x.OgType).HasMaxLength(50);
        builder.Property(x => x.Image).HasMaxLength(600);
        builder.Property(x => x.ImageAlt).HasMaxLength(200);
        builder.Property(x => x.TwitterCard).HasMaxLength(50);

        builder.HasIndex(x => x.Path).IsUnique();
        builder.HasIndex(x => x.CustomSlug).IsUnique().HasFilter("[CustomSlug] IS NOT NULL");

        builder.HasData(SeoSeeds.Pages);
    }
}

public class SeoRedirectConfig : IEntityTypeConfiguration<SeoRedirect>
{
    public void Configure(EntityTypeBuilder<SeoRedirect> builder)
    {
        builder.ToTable("SeoRedirects");
        builder.Property(x => x.FromPath).HasMaxLength(450).IsRequired();
        builder.Property(x => x.ToUrl).HasMaxLength(1000).IsRequired();
        builder.HasIndex(x => x.FromPath).IsUnique();
    }
}

public class SeoNotFoundLogConfig : IEntityTypeConfiguration<SeoNotFoundLog>
{
    public void Configure(EntityTypeBuilder<SeoNotFoundLog> builder)
    {
        builder.ToTable("SeoNotFoundLogs");
        builder.Property(x => x.Path).HasMaxLength(450).IsRequired();
        builder.Property(x => x.Referrer).HasMaxLength(600);
        builder.HasIndex(x => x.Path).IsUnique();
    }
}
