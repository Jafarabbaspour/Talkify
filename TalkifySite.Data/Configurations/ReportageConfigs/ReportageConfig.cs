using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TalkifySite.Domain.Models.Reportage;

namespace TalkifySite.Data.Configurations.ReportageConfigs;

public class ReportageConfig:IEntityTypeConfiguration<Reportage>
{
    public void Configure(EntityTypeBuilder<Reportage> builder)
    {
        #region Key

        builder.HasKey(s => s.Id);

        #endregion

        #region Validation

        builder.Property(s => s.Title).HasMaxLength(400);
        builder.Property(s => s.Description).HasMaxLength(800);
        builder.Property(s => s.LinkAddress).HasMaxLength(400);
        builder.Property(s => s.LinkTitle).HasMaxLength(400);
        builder.Property(s => s.Image).HasMaxLength(150);

        #endregion

    }
}