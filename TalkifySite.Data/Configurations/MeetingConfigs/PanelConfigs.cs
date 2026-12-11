using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TalkifySite.Domain.Models.Meeting;

namespace TalkifySite.Data.Configurations.MeetingConfigs;

public class ContactConfig : IEntityTypeConfiguration<Contact>
{
    public void Configure(EntityTypeBuilder<Contact> builder)
    {
        builder.Property(x => x.Name).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Email).HasMaxLength(200);
        builder.Property(x => x.Mobile).HasMaxLength(15);
        builder.HasIndex(x => x.OwnerUserId);
        builder.HasOne(x => x.OwnerUser).WithMany().HasForeignKey(x => x.OwnerUserId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class NotificationConfig : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.Property(x => x.Title).IsRequired().HasMaxLength(200);
        builder.Property(x => x.Body).HasMaxLength(500);
        builder.Property(x => x.Link).HasMaxLength(300);
        builder.HasIndex(x => new { x.UserId, x.IsRead });
        builder.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class ConversationConfig : IEntityTypeConfiguration<Conversation>
{
    public void Configure(EntityTypeBuilder<Conversation> builder)
    {
        builder.HasIndex(x => new { x.LowUserId, x.HighUserId }).IsUnique();
        builder.HasOne(x => x.LowUser).WithMany().HasForeignKey(x => x.LowUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.HighUser).WithMany().HasForeignKey(x => x.HighUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(x => x.Messages).WithOne(x => x.Conversation).HasForeignKey(x => x.ConversationId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class ConversationMessageConfig : IEntityTypeConfiguration<ConversationMessage>
{
    public void Configure(EntityTypeBuilder<ConversationMessage> builder)
    {
        builder.Property(x => x.Text).IsRequired().HasMaxLength(1000);
        builder.HasIndex(x => new { x.ConversationId, x.CreatedDate });
    }
}
