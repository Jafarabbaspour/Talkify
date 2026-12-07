using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskjooSite.Domain.Models.Contact;
using TaskjooSite.Domain.Models.Customer;

namespace TaskjooSite.Data.Configurations.CustomerConfigs;

public class CustomerReviewConfig:IEntityTypeConfiguration<CustomerReview>
{
    public void Configure(EntityTypeBuilder<CustomerReview> builder)
    {
        #region Key

        builder.HasKey(u => u.Id);

        #endregion

        #region Property

        builder.Property(u=> u.Name).HasMaxLength(200).IsRequired();
        builder.Property(u=> u.Review).HasMaxLength(500).IsRequired();
        builder.Property(u=> u.TitleOfCustomer).HasMaxLength(200);
        builder.Property(u=> u.Image).HasMaxLength(50);

        #endregion
    }
}