
using Microsoft.EntityFrameworkCore;
using TalkifySite.Data.Seeds;
using TalkifySite.Domain.Models.About;
using TalkifySite.Domain.Models.Captcha;
using TalkifySite.Domain.Models.Contact;
using TalkifySite.Domain.Models.Permission;
using TalkifySite.Domain.Models.Role;
using TalkifySite.Domain.Models.Setting;
using TalkifySite.Domain.Models.SmsProvider;
using TalkifySite.Domain.Models.Ticket;
using TalkifySite.Infra.Data.Seeds;

namespace TalkifySite.Data.Seeds;

public static class ApplicationSeeds
{
    public static ModelBuilder AddApplicationSeeds(this ModelBuilder modelBuilder)
    {

        modelBuilder.Entity<ContactInfo>().HasData(ContactInformationSeeds.ContactUsInformation);
        
        modelBuilder.Entity<TicketPriority>().HasData(TicketPrioritySeeds.TicketPriorities);
        
        modelBuilder.Entity<SmsProvider>().HasData(SmsProviderSeeds.SmsProviders);

        modelBuilder.Entity<About>().HasData(AboutSeeds.AboutUs);
        
        modelBuilder.Entity<Captcha>().HasData(CaptchaSeeds.CaptchaList);
        modelBuilder.Entity<CaptchaSetting>().HasData(CaptchaSeeds.CaptchaSettingList);

        modelBuilder.Entity<Setting>().HasData(SiteSettingSeeds.SiteSettings);
        
        modelBuilder.Entity<Permission>().HasData(PermissionSeeds.Permissions);

        modelBuilder.Entity<Role>().HasData(RoleSeeds.Roles);
        
        foreach (var permission in PermissionSeeds.Permissions)
        {
            modelBuilder.Entity<RolePermissionMapping>().HasData([
                new(1, permission.Id) 
            ]);
        }
        
        return modelBuilder;
    }
}