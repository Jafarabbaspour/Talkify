
using TaskjooSite.Domain.Models.SmsProvider;
using Microsoft.EntityFrameworkCore;
using TaskjooSite.Data.Seeds;
using TaskjooSite.Domain.Models.About;
using TaskjooSite.Domain.Models.Blog;
using TaskjooSite.Domain.Models.Contact;
using TaskjooSite.Domain.Models.Customer;
using TaskjooSite.Domain.Models.Discount;
using TaskjooSite.Domain.Models.ElectronicSymbol;
using TaskjooSite.Domain.Models.Faq;
using TaskjooSite.Domain.Models.JobOpportunities;
using TaskjooSite.Domain.Models.License;
using TaskjooSite.Domain.Models.PaymentGateway;
using TaskjooSite.Domain.Models.Permission;
using TaskjooSite.Domain.Models.Plan;
using TaskjooSite.Domain.Models.Reportage;
using TaskjooSite.Domain.Models.Role;
using TaskjooSite.Domain.Models.Setting;
using TaskjooSite.Domain.Models.SocialMedia;
using TaskjooSite.Domain.Models.Subscribe;
using TaskjooSite.Domain.Models.TargetAudience;
using TaskjooSite.Domain.Models.Ticket;
using TaskjooSite.Domain.Models.User;
using TaskjooSite.Domain.Models.Wallets;

namespace TaskjooSite.Data.Context
{
    public class TaskjooSiteDbContext(DbContextOptions<TaskjooSiteDbContext> options)
        : DbContext(options)
    {
        #region DbSets

        public DbSet<About> About { get; set; }
        public DbSet<AboutSummary> AboutSummaries { get; set; }
        public DbSet<WhyUs> WhyUs { get; set; }
        public DbSet<Blog> Blogs { get; set; }
        public DbSet<BlogComment> BlogComments { get; set; }
        public DbSet<BlogLike> BlogLikes { get; set; }
        public DbSet<BlogTag> BlogTags { get; set; }
        public DbSet<ContactForm> ContactForms { get; set; }
        public DbSet<ContactInfo> ContactInfo { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<CustomerReview> CustomerReviews { get; set; }
        public DbSet<Discount> Discounts { get; set; }
        public DbSet<Faq> Faqs { get; set; }
        public DbSet<JobForm> JobForms { get; set; }
        public DbSet<JobOpportunity> JobOpportunities { get; set; }
        public DbSet<License> Licenses { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<RolePermissionMapping> RolePermissionMappings { get; set; }
        public DbSet<OptionOfSoftware> OptionsOfSoftware { get; set; }
        public DbSet<Plan> Plans { get; set; }
        public DbSet<PlanItem> PlanItems { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserRoleMapping> UserRoleMappings { get; set; }
        public DbSet<Setting> Settings { get; set; }
        public DbSet<SmsProvider> SmsProviders { get; set; }
        public DbSet<SocialMedia> SocialMedia { get; set; }
        public DbSet<Subscribe> Subscribes { get; set; }
        public DbSet<TargetAudience> TargetAudiences { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<TicketMessage> TicketMessages { get; set; }
        public DbSet<TicketPriority> TicketPriorities { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<DiscountUserMapping> DiscountUserMappings { get; set; }
        public DbSet<DiscountPlanMapping> DiscountPlanMappings { get; set; }
        public DbSet<DiscountPlanItemMapping> DiscountPlanItemMappings { get; set; }
        public DbSet<PaymentGateway> PaymentGateway { get; set; }
        public DbSet<Wallet> Wallets { get; set; }
        public DbSet<ElectronicSymbol> ElectronicSymbols { get; set; }
        public DbSet<Reportage> Reportage { get; set; }
       
        #endregion
        
        #region OnModelCreating

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.AddApplicationSeeds()
                .ApplyConfigurationsFromAssembly(GetType().Assembly);

            foreach (var relationship in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.Restrict;
            }

            base.OnModelCreating(modelBuilder);
        }

        #endregion
    }
}