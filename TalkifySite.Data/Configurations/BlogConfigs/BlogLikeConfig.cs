using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TalkifySite.Domain.Models.Blog;

namespace TalkifySite.Data.Configurations.BlogConfigs;

public class BlogLikeConfig : IEntityTypeConfiguration<BlogLike>
{
    public void Configure(EntityTypeBuilder<BlogLike> builder)
    {
        builder.Property(x => x.IpAddress).HasMaxLength(45);

        // the database keeps one vote when two clicks arrive at the same moment
        builder.HasIndex(x => new { x.BlogId, x.UserId }).IsUnique().HasFilter("[UserId] IS NOT NULL");
        builder.HasIndex(x => new { x.BlogId, x.IpAddress }).IsUnique().HasFilter("[UserId] IS NULL");
    }
}
