using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TalkifySite.Domain.Models.Meeting;
using TalkifySite.Domain.Models.Plan;

namespace TalkifySite.Data.Configurations.MeetingConfigs;

public class MeetingConfig : IEntityTypeConfiguration<Meeting>
{
    public void Configure(EntityTypeBuilder<Meeting> builder)
    {
        builder.Property(x => x.Code).IsRequired().HasMaxLength(20);
        builder.HasIndex(x => x.Code).IsUnique();
        builder.Property(x => x.Title).IsRequired().HasMaxLength(200);
        builder.Property(x => x.Description).HasMaxLength(2000);
        builder.Property(x => x.PasswordHash).HasMaxLength(200);
        builder.HasIndex(x => new { x.HostUserId, x.Status });

        builder.HasOne(x => x.HostUser).WithMany().HasForeignKey(x => x.HostUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(x => x.Participants).WithOne(x => x.Meeting).HasForeignKey(x => x.MeetingId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class MeetingParticipantConfig : IEntityTypeConfiguration<MeetingParticipant>
{
    public void Configure(EntityTypeBuilder<MeetingParticipant> builder)
    {
        builder.Property(x => x.DisplayName).IsRequired().HasMaxLength(60);
        builder.HasIndex(x => x.Key).IsUnique();
        builder.HasIndex(x => new { x.MeetingId, x.Status });
    }
}

public class UserPlanConfig : IEntityTypeConfiguration<UserPlan>
{
    public void Configure(EntityTypeBuilder<UserPlan> builder)
    {
        builder.HasIndex(x => x.UserId);
        builder.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.PlanItem).WithMany().HasForeignKey(x => x.PlanItemId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class MeetingRecordingConfig : IEntityTypeConfiguration<MeetingRecording>
{
    public void Configure(EntityTypeBuilder<MeetingRecording> builder)
    {
        builder.Property(x => x.Title).IsRequired().HasMaxLength(200);
        builder.Property(x => x.FileName).IsRequired().HasMaxLength(60);
        builder.HasIndex(x => x.OwnerUserId);
        builder.HasOne(x => x.Meeting).WithMany().HasForeignKey(x => x.MeetingId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.OwnerUser).WithMany().HasForeignKey(x => x.OwnerUserId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class RoomConfig : IEntityTypeConfiguration<Room>
{
    public void Configure(EntityTypeBuilder<Room> builder)
    {
        builder.Property(x => x.Name).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Description).HasMaxLength(500);
        builder.Property(x => x.Slug).IsRequired().HasMaxLength(20);
        builder.Property(x => x.PasswordHash).HasMaxLength(200);
        builder.HasIndex(x => x.Slug).IsUnique();
        builder.HasIndex(x => x.OwnerUserId);
        builder.HasOne(x => x.OwnerUser).WithMany().HasForeignKey(x => x.OwnerUserId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class WebinarConfig : IEntityTypeConfiguration<Webinar>
{
    public void Configure(EntityTypeBuilder<Webinar> builder)
    {
        builder.Property(x => x.Speaker).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Topics).HasMaxLength(500);
        builder.HasIndex(x => x.OwnerUserId);
        builder.HasIndex(x => x.MeetingId).IsUnique();
        builder.HasOne(x => x.OwnerUser).WithMany().HasForeignKey(x => x.OwnerUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Meeting).WithMany().HasForeignKey(x => x.MeetingId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(x => x.Registrations).WithOne(x => x.Webinar).HasForeignKey(x => x.WebinarId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class WebinarRegistrationConfig : IEntityTypeConfiguration<WebinarRegistration>
{
    public void Configure(EntityTypeBuilder<WebinarRegistration> builder)
    {
        builder.Property(x => x.Name).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Mobile).IsRequired().HasMaxLength(15);
        builder.Property(x => x.Email).HasMaxLength(200);
        builder.HasIndex(x => x.Key).IsUnique();
        builder.HasIndex(x => new { x.WebinarId, x.Mobile }).IsUnique();
    }
}
