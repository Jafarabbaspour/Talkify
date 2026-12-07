using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskjooSite.Domain.Models.Contact;

namespace TaskjooSite.Data.Configurations.ContactConfigs;

public class ContactFormConfig:IEntityTypeConfiguration<ContactForm>
{
    public void Configure(EntityTypeBuilder<ContactForm> builder)
    {
        #region Key

        builder.HasKey(u => u.Id);

        #endregion

        #region Property

        builder.Property(u=> u.FullName).HasMaxLength(50).IsRequired();
        builder.Property(u=> u.PhoneNumber).HasMaxLength(20).IsRequired();
        builder.Property(u=> u.Text).HasMaxLength(1000).IsRequired();
        builder.Property(u=> u.Answer).HasMaxLength(1000);
        builder.Property(u=> u.Subject).HasMaxLength(250);
        builder.Property(u=> u.Email).HasMaxLength(50);

        #endregion
    }
}