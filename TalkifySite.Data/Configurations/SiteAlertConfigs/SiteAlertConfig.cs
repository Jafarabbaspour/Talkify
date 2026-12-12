using TalkifySite.Domain.Models.SiteAlerts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TalkifySite.Data.Configurations.SiteAlertConfigs;

public class SiteAlertConfig : IEntityTypeConfiguration<SiteAlert>
{
    public void Configure(EntityTypeBuilder<SiteAlert> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Type).IsRequired();

        builder.Property(x => x.Text)
            .HasMaxLength(2000)
            .IsRequired();

        // every page render asks for the alerts of one destination
        builder.HasIndex(x => x.Destination);
    }
}
