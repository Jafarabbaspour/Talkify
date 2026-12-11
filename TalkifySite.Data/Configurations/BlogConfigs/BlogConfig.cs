using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TalkifySite.Data.Configurations.BlogConfigs;

public class BlogConfig : IEntityTypeConfiguration<Domain.Models.Blog.Blog>
{
    public void Configure(EntityTypeBuilder<Domain.Models.Blog.Blog> builder)
    {
        #region Key

        builder.HasKey(x => x.Id);

        #endregion

        #region Validations

        builder.Property(x => x.Title)
            .HasMaxLength(300)
            .IsRequired();

        builder.Property(x => x.Slug)
            .HasMaxLength(350)
            .IsRequired();

        builder.Property(x => x.ShortDescription)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(x => x.Description)
            .IsRequired();

        builder.Property(x => x.Image)
            .HasMaxLength(100);
        
        builder.Property(x => x.Video)
            .HasMaxLength(100);
        
        builder.Property(x => x.ShortLink)
            .HasMaxLength(20);

        #endregion

        #region Relations

        builder.HasOne(x => x.Category)
            .WithMany(x => x.Blogs)
            .HasForeignKey(x => x.CategoryId);
        
        builder.HasMany(x => x.BlogComments)
            .WithOne(x => x.Blog)
            .HasForeignKey(x => x.BlogId);
        
        builder.HasMany(x => x.BlogTags)
            .WithOne(x => x.Blog)
            .HasForeignKey(x => x.BlogId);
        
        builder.HasMany(x => x.BlogLikes)
            .WithOne(x => x.Blog)
            .HasForeignKey(x => x.BlogId);
        
      
        #endregion
    }
}