using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TalkifySite.Domain.Models.Ticket;

namespace TalkifySite.Data.Configurations.TicketConfigs;

public class TicketConfig : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        #region Key

        builder.HasKey(x => x.Id);

        #endregion

        #region Properties

        builder.Property(x => x.Title)
            .HasMaxLength(60)
            .IsRequired();

        builder.Property(x => x.ReadBySupporter)
            .IsRequired();

        builder.Property(x => x.ReadByUser)
            .IsRequired();

        builder.Property(x => x.TicketStatus)
            .IsRequired();

        #endregion

        #region Relations

        builder
            .HasOne(x => x.User)
            .WithMany(x => x.Tickets)
            .HasForeignKey(x => x.UserId);

        builder
            .HasOne(x => x.Priority)
            .WithMany(x => x.Tickets)
            .HasForeignKey(x => x.PriorityId);

        #endregion
    }
}