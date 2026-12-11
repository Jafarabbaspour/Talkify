using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TalkifySite.Data.Configurations.ContactConfigs;

public class ContactUsInformationConfiguration:IEntityTypeConfiguration<Domain.Models.Contact.ContactInfo>
{
    public void Configure(EntityTypeBuilder<Domain.Models.Contact.ContactInfo> builder)
    {
        #region Key

        builder.HasKey(x => x.Id);

        #endregion

        #region Property

        builder.Property(x => x.Address).HasMaxLength(500);
        builder.Property(x => x.Email).HasMaxLength(150);
        builder.Property(x=> x.PhoneNumber).IsRequired().HasMaxLength(150);
        builder.Property(x => x.TimeToContact).IsRequired().HasMaxLength(300);
        
        #endregion
    }

  
}