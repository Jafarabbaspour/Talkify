using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TalkifySite.Data.Configurations.BlogConfigs;

public class BlogCommentConfig : IEntityTypeConfiguration<Domain.Models.Blog.BlogComment>
{
    public void Configure(EntityTypeBuilder<Domain.Models.Blog.BlogComment> builder)
    {
        #region Key

        builder.HasKey(x => x.Id);

        #endregion

        #region Validations

        builder.Property(x => x.FullName)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(x => x.PhoneNumber)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.Review)
            .HasMaxLength(500)
            .IsRequired();
        
        #endregion
        
    }
}