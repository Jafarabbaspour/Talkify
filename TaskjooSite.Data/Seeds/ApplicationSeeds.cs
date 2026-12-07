
using Microsoft.EntityFrameworkCore;
using TaskjooSite.Data.Seeds;
using TaskjooSite.Domain.Models.About;
using TaskjooSite.Domain.Models.Contact;
using TaskjooSite.Domain.Models.Permission;
using TaskjooSite.Domain.Models.Role;
using TaskjooSite.Domain.Models.Setting;
using TaskjooSite.Domain.Models.SmsProvider;
using TaskjooSite.Domain.Models.Ticket;
using TaskjooSite.Infra.Data.Seeds;

namespace TaskjooSite.Data.Seeds;

public static class ApplicationSeeds
{
    public static ModelBuilder AddApplicationSeeds(this ModelBuilder modelBuilder)
    {

        modelBuilder.Entity<ContactInfo>().HasData(ContactInformationSeeds.ContactUsInformation);
        
        modelBuilder.Entity<TicketPriority>().HasData(TicketPrioritySeeds.TicketPriorities);
        
        modelBuilder.Entity<SmsProvider>().HasData(SmsProviderSeeds.SmsProviders);

        modelBuilder.Entity<About>().HasData(AboutSeeds.AboutUs);
        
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