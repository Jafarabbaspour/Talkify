using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskjooSite.Domain.Models.Ticket;

namespace TaskjooSite.Data.Configurations.TicketPriorityConfigs;

public class TicketPriorityConfig : IEntityTypeConfiguration<TicketPriority>
{
    public void Configure(EntityTypeBuilder<TicketPriority> builder)
    {
        #region Key

        builder.HasKey(x => x.Id);

        #endregion

        #region Properties

        builder.Property(x => x.Title)
            .HasMaxLength(60)
            .IsRequired();

        #endregion
    }
}