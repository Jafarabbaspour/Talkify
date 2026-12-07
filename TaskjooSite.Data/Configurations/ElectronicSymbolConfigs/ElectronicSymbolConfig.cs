using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskjooSite.Domain.Models.ElectronicSymbol;

namespace TaskjooSite.Data.Configurations.ElectronicSymbolConfigs;

public class ElectronicSymbolConfig:IEntityTypeConfiguration<ElectronicSymbol>
{
    public void Configure(EntityTypeBuilder<ElectronicSymbol> builder)
    {
        #region Key

        builder.HasKey(s => s.Id);

        #endregion

        #region Validation

        builder.Property(s => s.Title).HasMaxLength(350);
        builder.Property(s => s.Url).HasMaxLength(650);
        builder.Property(s => s.Image).HasMaxLength(50);

        #endregion

    }
}