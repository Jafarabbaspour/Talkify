using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TaskjooSite.Data.Configurations.BlogConfigs;

public class BlogTagConfig : IEntityTypeConfiguration<Domain.Models.Blog.BlogTag>
{
    public void Configure(EntityTypeBuilder<Domain.Models.Blog.BlogTag> builder)
    {
        #region Key

        builder.HasKey(x => x.Id);

        #endregion

        #region Validations

        builder.Property(x => x.Name)
            .HasMaxLength(100)
            .IsRequired();
        
        
        #endregion
        
    }
}