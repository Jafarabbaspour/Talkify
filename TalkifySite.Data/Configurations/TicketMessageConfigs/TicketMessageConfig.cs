using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TalkifySite.Domain.Models.Ticket;

namespace TalkifySite.Data.Configurations.TicketMessageConfigs;

public class TicketMessageConfig : IEntityTypeConfiguration<TicketMessage>
{
    public void Configure(EntityTypeBuilder<TicketMessage> builder)
    {
        #region Key

        builder.HasKey(x => x.Id);

        #endregion

        #region Properties

        builder.Property(x => x.Message)
            .HasMaxLength(1000)
            .IsRequired();

        builder.Property(x => x.Attachment)
            .HasMaxLength(150)
            .IsRequired(false);

        builder.Property(x => x.ReadBySupporter)
            .IsRequired();

        builder.Property(x => x.ReadByUser)
            .IsRequired();

        #endregion

    }
}