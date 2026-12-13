using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TalkifySite.Domain.Models.Api;

namespace TalkifySite.Data.Configurations.ApiConfigs;

public class ApiRequestConfig : IEntityTypeConfiguration<ApiRequest>
{
    public void Configure(EntityTypeBuilder<ApiRequest> builder)
    {
        builder.ToTable("ApiRequest");
        builder.HasKey(u => u.Id);

        builder.Property(u => u.Mobile).HasMaxLength(13).IsRequired();
        builder.Property(u => u.UserDescription).HasMaxLength(2000).IsRequired();
        builder.Property(u => u.ContractDetails).HasMaxLength(4000);
        builder.Property(u => u.Note).HasMaxLength(2000);
        builder.Property(u => u.SmsText).HasMaxLength(500);

        builder.HasOne<TalkifySite.Domain.Models.User.User>().WithMany().HasForeignKey(u => u.UserId);
        builder.HasOne<TalkifySite.Domain.Models.User.User>().WithMany().HasForeignKey(u => u.AdminId);
    }
}
