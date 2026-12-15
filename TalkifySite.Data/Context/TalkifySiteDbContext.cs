
using TalkifySite.Domain.Models.SmsProvider;
using Microsoft.EntityFrameworkCore;
using TalkifySite.Data.Seeds;
using TalkifySite.Domain.Models.About;
using TalkifySite.Domain.Models.Blog;
using TalkifySite.Domain.Models.Contact;
using TalkifySite.Domain.Models.Customer;
using TalkifySite.Domain.Models.Discount;
using TalkifySite.Domain.Models.ElectronicSymbol;
using TalkifySite.Domain.Models.Faq;
using TalkifySite.Domain.Models.JobOpportunities;
using TalkifySite.Domain.Models.License;
using TalkifySite.Domain.Models.PaymentGateway;
using TalkifySite.Domain.Models.Permission;
using TalkifySite.Domain.Models.Plan;
using TalkifySite.Domain.Models.Reportage;
using TalkifySite.Domain.Models.Role;
using TalkifySite.Domain.Models.Setting;
using TalkifySite.Domain.Models.SocialMedia;
using TalkifySite.Domain.Models.Subscribe;
using TalkifySite.Domain.Models.TargetAudience;
using TalkifySite.Domain.Models.Ticket;
using TalkifySite.Domain.Models.User;
using TalkifySite.Domain.Models.Wallet;
using TalkifySite.Domain.Models.Order;
using TalkifySite.Domain.Models.PaymentRequest;

namespace TalkifySite.Data.Context
{
    public class TalkifySiteDbContext(DbContextOptions<TalkifySiteDbContext> options)
        : DbContext(options)
    {
        #region DbSets

        public DbSet<About> About { get; set; }
        public DbSet<AboutSummary> AboutSummaries { get; set; }
        public DbSet<WhyUs> WhyUs { get; set; }
        public DbSet<Feature> Features { get; set; }
        public DbSet<TalkifySite.Domain.Models.Meeting.Meeting> Meetings { get; set; }
        public DbSet<TalkifySite.Domain.Models.Meeting.MeetingParticipant> MeetingParticipants { get; set; }
        public DbSet<TalkifySite.Domain.Models.Plan.UserPlan> UserPlans { get; set; }
        public DbSet<TalkifySite.Domain.Models.Meeting.MeetingRecording> MeetingRecordings { get; set; }
        public DbSet<TalkifySite.Domain.Models.Meeting.Room> Rooms { get; set; }
        public DbSet<TalkifySite.Domain.Models.Meeting.Webinar> Webinars { get; set; }
        public DbSet<TalkifySite.Domain.Models.Meeting.WebinarRegistration> WebinarRegistrations { get; set; }
        public DbSet<Blog> Blogs { get; set; }
        public DbSet<BlogComment> BlogComments { get; set; }
        public DbSet<BlogLike> BlogLikes { get; set; }
        public DbSet<BlogTag> BlogTags { get; set; }
        public DbSet<ContactForm> ContactForms { get; set; }
        public DbSet<TalkifySite.Domain.Models.Api.ApiRequest> ApiRequests { get; set; }
        public DbSet<ContactInfo> ContactInfo { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<CustomerReview> CustomerReviews { get; set; }
        public DbSet<Discount> Discounts { get; set; }
        public DbSet<TalkifySite.Domain.Models.Captcha.Captcha> Captchas { get; set; }
    public DbSet<TalkifySite.Domain.Models.Captcha.CaptchaSetting> CaptchaSettings { get; set; }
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
        public DbSet<TaxInfo> TaxInfos { get; set; }
        public DbSet<TalkifySite.Domain.Models.Seo.SeoSetting> SeoSettings { get; set; }
        public DbSet<TalkifySite.Domain.Models.Seo.SeoPage> SeoPages { get; set; }
        public DbSet<TalkifySite.Domain.Models.Seo.SeoRedirect> SeoRedirects { get; set; }
        public DbSet<TalkifySite.Domain.Models.Seo.SeoNotFoundLog> SeoNotFoundLogs { get; set; }
        public DbSet<SmsProvider> SmsProviders { get; set; }
        public DbSet<SocialMedia> SocialMedia { get; set; }
        public DbSet<Subscribe> Subscribes { get; set; }
        public DbSet<TargetAudience> TargetAudiences { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<TicketMessage> TicketMessages { get; set; }
        public DbSet<TicketPriority> TicketPriorities { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<UserPreference> UserPreferences { get; set; }
        public DbSet<DiscountUserMapping> DiscountUserMappings { get; set; }
        public DbSet<DiscountPlanMapping> DiscountPlanMappings { get; set; }
        public DbSet<DiscountPlanItemMapping> DiscountPlanItemMappings { get; set; }
        public DbSet<PaymentGateway> PaymentGateway { get; set; }
        public DbSet<Wallet> Wallets { get; set; }
        public DbSet<WalletTransaction> WalletTransactions { get; set; }
        public DbSet<WalletTransactionAudit> WalletTransactionAudits { get; set; }
        public DbSet<PaymentRequest> PaymentRequests { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<TalkifySite.Domain.Models.Order.OfficialInvoice> OfficialInvoices { get; set; }
        public DbSet<TalkifySite.Domain.Models.Meeting.Contact> Contacts { get; set; }
        public DbSet<TalkifySite.Domain.Models.Meeting.Notification> Notifications { get; set; }
        public DbSet<TalkifySite.Domain.Models.Meeting.Conversation> Conversations { get; set; }
        public DbSet<TalkifySite.Domain.Models.Meeting.ConversationMessage> ConversationMessages { get; set; }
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