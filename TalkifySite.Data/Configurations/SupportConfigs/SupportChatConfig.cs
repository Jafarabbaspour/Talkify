using TalkifySite.Domain.Models.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TalkifySite.Data.Configurations.SupportConfigs;

public class SupportConversationConfig : IEntityTypeConfiguration<SupportConversation>
{
    public void Configure(EntityTypeBuilder<SupportConversation> builder)
    {
        builder.ToTable("SupportConversations");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.VisitorKeyHash).HasMaxLength(64);

        // one conversation per user and per anonymous visitor
        builder.HasIndex(x => x.UserId).IsUnique().HasFilter("[UserId] IS NOT NULL");
        builder.HasIndex(x => x.VisitorKeyHash).IsUnique().HasFilter("[VisitorKeyHash] IS NOT NULL");
        // admin list paging
        builder.HasIndex(x => new { x.LastMessageAt, x.Id });

        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class SupportMessageConfig : IEntityTypeConfiguration<SupportMessage>
{
    public void Configure(EntityTypeBuilder<SupportMessage> builder)
    {
        builder.ToTable("SupportMessages");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Text).HasMaxLength(SupportMessage.TextMaxLength);
        builder.Property(x => x.StoredFileName).HasMaxLength(100);
        builder.Property(x => x.OriginalFileName).HasMaxLength(SupportMessage.FileNameMaxLength);

        // paging newest-first inside a conversation, unread counts
        builder.HasIndex(x => new { x.ConversationId, x.Id });
        builder.HasIndex(x => new { x.ConversationId, x.IsFromAdmin, x.ReadAt });

        builder.HasOne(x => x.Conversation)
            .WithMany(x => x.Messages)
            .HasForeignKey(x => x.ConversationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.SenderUser)
            .WithMany()
            .HasForeignKey(x => x.SenderUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
