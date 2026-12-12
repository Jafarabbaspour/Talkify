using TalkifySite.Domain.Models.Notification;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TalkifySite.Data.Configurations.NotificationConfigs;

public class AdminNotificationConfig : IEntityTypeConfiguration<AdminNotification>
{
    public void Configure(EntityTypeBuilder<AdminNotification> builder)
    {
        builder.ToTable("AdminNotifications");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.SourceId).HasMaxLength(64).IsRequired();
        builder.Property(x => x.Title).HasMaxLength(AdminNotification.TitleMaxLength).IsRequired();
        builder.Property(x => x.Message).HasMaxLength(AdminNotification.MessageMaxLength).IsRequired();
        builder.Property(x => x.Sender).HasMaxLength(AdminNotification.SenderMaxLength).IsRequired();

        // one notification per event, even when two requests race
        builder.HasIndex(x => new { x.Type, x.SourceId }).IsUnique();
        // unread badge
        builder.HasIndex(x => x.IsRead);
    }
}
