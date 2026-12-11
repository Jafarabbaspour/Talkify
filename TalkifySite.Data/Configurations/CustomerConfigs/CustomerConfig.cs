using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TalkifySite.Domain.Models.Contact;
using TalkifySite.Domain.Models.Customer;

namespace TalkifySite.Data.Configurations.CustomerConfigs;

public class CustomerConfig:IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        #region Key

        builder.HasKey(u => u.Id);

        #endregion

        #region Property

        builder.Property(u=> u.Title).HasMaxLength(200).IsRequired();
        builder.Property(u=> u.Image).HasMaxLength(50).IsRequired();
        builder.Property(u=> u.Url).HasMaxLength(200);
       

        #endregion
    }
}