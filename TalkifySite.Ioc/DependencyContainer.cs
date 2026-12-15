using Microsoft.Extensions.DependencyInjection;
using TalkifySite.Application.Services.Implementations;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Data.Repositories;
using TalkifySite.Domain.Contracts;
using TopLearn.Domain.Contracts;


namespace TalkifySite;

public static class DependencyContainer
{
    public static IServiceCollection RegisterServices(this IServiceCollection services)
    {
        #region Services

        services.AddScoped<IAboutUsService, AboutUsService>();
        services.AddScoped<IAboutUsSummaryService, AboutSummaryService>();
        services.AddScoped<IBlogCommentService, BlogCommentService>();
        services.AddScoped<IBlogService, BlogService>();
        services.AddScoped<IContactFormService, ContactFormService>();
        services.AddScoped<IApiRequestService, ApiRequestService>();
        services.AddScoped<IContactInformationService, ContactInformationService>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<ICustomerReviewService, CustomerReviewService>();
        services.AddScoped<IDiscountService, DiscountService>();
        services.AddScoped<IEmailSenderService, EmailSenderService>();
        services.AddScoped<IFaqService, FaqService>();
        services.AddScoped<IJobService, JobService>();
        services.AddScoped<IJobFormService, JobFormService>();
        services.AddScoped<ILicenseService, LicenseService>();
        services.AddScoped<IMemoryCacheService, MemoryCacheService>();
        services.AddScoped<IOptionOfSoftwareService, OptionOfSoftwareService>();
        services.AddScoped<IPermissionService, PermissionService>();
        services.AddScoped<IPlanItemService, PlanItemService>();
        services.AddScoped<IPlanService, PlanService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddMemoryCache();
        services.AddScoped<ISeoSettingRepository, SeoSettingRepository>();
        services.AddScoped<ISeoPageRepository, SeoPageRepository>();
        services.AddScoped<ISeoRedirectRepository, SeoRedirectRepository>();
        services.AddScoped<ISeoNotFoundLogRepository, SeoNotFoundLogRepository>();
        services.AddScoped<ISeoContentRepository, SeoContentRepository>();
        services.AddScoped<TalkifySite.Application.Seo.SeoCache>();
        services.AddScoped<ISeoService, SeoService>();
        services.AddScoped<ISeoAdminService, SeoAdminService>();
        services.AddScoped<ISettingService, SettingService>();
        services.AddScoped<ICaptchaRepository, CaptchaRepository>();
services.AddScoped<ICaptchaSettingRepository, CaptchaSettingRepository>();
services.AddScoped<ISmsService, SmsService>();
        services.AddScoped<ISocialMediaService, SocialMediaService>();
        services.AddScoped<ISubscribeService, SubscribeService>();
        services.AddScoped<ITargetAudienceService, TargetAudienceService>();
        services.AddScoped<ITicketMessageService, TicketMessageService>();
        services.AddScoped<ITicketPriorityService, TicketPriorityService>();
        services.AddScoped<ITicketService, TicketService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IUserActivityService, UserActivityService>();
        services.AddScoped<IViewRenderService, ViewRenderService>();
        services.AddScoped<IWhyUsService, WhyUsService>();
        services.AddScoped<IFeatureService, FeatureService>();
        services.AddSingleton<AsyncKeyedLock.AsyncKeyedLocker<Guid>>();
        services.AddScoped<IPaymentRequestService, PaymentRequestService>();
        services.AddScoped<IWalletService, WalletService>();
        services.AddScoped<TalkifySite.Domain.Contracts.ISupportConversationRepository, TalkifySite.Data.Repositories.SupportConversationRepository>();
        services.AddScoped<TalkifySite.Domain.Contracts.ISupportMessageRepository, TalkifySite.Data.Repositories.SupportMessageRepository>();
        services.AddScoped<TalkifySite.Domain.Contracts.IAdminNotificationRepository, TalkifySite.Data.Repositories.AdminNotificationRepository>();
        services.AddScoped<TalkifySite.Application.Services.Interfaces.ISupportChatService, TalkifySite.Application.Services.Implementations.SupportChatService>();
        services.AddScoped<TalkifySite.Domain.Contracts.ISiteAlertRepository, TalkifySite.Data.Repositories.SiteAlertRepository>();
        services.AddScoped<TalkifySite.Application.Services.Interfaces.ISiteAlertService, TalkifySite.Application.Services.Implementations.SiteAlertService>();
        services.AddScoped<TalkifySite.Application.Services.Interfaces.IAdminNotificationService, TalkifySite.Application.Services.Implementations.AdminNotificationService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IOfficialInvoiceService, OfficialInvoiceService>();
        services.AddScoped<ISubscriptionService, SubscriptionService>();
        services.AddScoped<IFinancialReportRepository, FinancialReportRepository>();
        services.AddScoped<IFinancialReportService, FinancialReportService>();
        services.AddScoped<IAdminDashboardRepository, AdminDashboardRepository>();
        services.AddScoped<IAdminDashboardService, AdminDashboardService>();
        services.AddScoped<IPaymentSmsService, PaymentSmsService>();
        services.AddScoped<IMeetingService, MeetingService>();
        services.AddScoped<IRecordingService, RecordingService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IContactService, ContactService>();
        services.AddScoped<IMessageService, MessageService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<ILiveKitService, LiveKitService>();
        services.AddScoped<ISmsProviderService, SmsProviderService>();
        services.AddScoped<IReportageService, ReportageService>();
        services.AddScoped<IPaymentGatewayService, PaymentGatewayService>();
        services.AddScoped<IElectronicSymbolService, ElectronicSymbolService>();
        services.AddScoped<IBlogCategoryService, BlogCategoryService>();

        #endregion

        #region Repositories

        services.AddScoped<IAboutRepository, AboutRepository>();
        services.AddScoped<IAboutSummaryRepository, AboutSummaryRepository>();
        services.AddScoped<IBlogCommentRepository, BlogCommentRepository>();
        services.AddScoped<IBlogRepository, BlogRepository>();
        services.AddScoped<IContactFormRepository, ContactFormRepository>();
        services.AddScoped<IApiRequestRepository, ApiRequestRepository>();
        services.AddScoped<IContactInformationRepository, ContactInformationRepository>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<ICustomerReviewRepository, CustomerReviewRepository>();
        services.AddScoped<IDiscountRepository, DiscountRepository>();
        services.AddScoped<IFaqRepository, FaqRepository>();
        services.AddScoped<IJobRepository, JobRepository>();
        services.AddScoped<IJobFormRepository, JobFormRepository>();
        services.AddScoped<ILicenseRepository, LicenseRepository>();
        services.AddScoped<IOptionOfSoftwareRepository, OptionOfSoftwareRepository>();
        services.AddScoped<IPermissionRepository, PermissionRepository>();
        services.AddScoped<IPlanItemRepository, PlanItemRepository>();
        services.AddScoped<IPlanRepository, PlanRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<ISettingRepository, SettingRepository>();
        services.AddScoped<ITaxInfoRepository, TaxInfoRepository>();
        services.AddScoped<ISocialMediaRepository, SocialMediaRepository>();
        services.AddScoped<ISubscribeRepository, SubscribeRepository>();
        services.AddScoped<ITargetAudienceRepository, TargetAudienceRepository>();
        services.AddScoped<ITicketMessageRepository, TicketMessageRepository>();
        services.AddScoped<ITicketPriorityRepository, TicketPriorityRepository>();
        services.AddScoped<ITicketRepository, TicketRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUserActivityRepository, UserActivityRepository>();
        services.AddScoped<IUserPreferenceRepository, UserPreferenceRepository>();
        services.AddScoped<IWhyUsRepository, WhyUsRepository>();
        services.AddScoped<IFeatureRepository, FeatureRepository>();
        services.AddScoped<IMeetingRepository, MeetingRepository>();
        services.AddScoped<IMeetingParticipantRepository, MeetingParticipantRepository>();
        services.AddScoped<IUserPlanRepository, UserPlanRepository>();
        services.AddScoped<IMeetingRecordingRepository, MeetingRecordingRepository>();
        services.AddScoped<IContactRepository, ContactRepository>();
        services.AddScoped<INotificationRepository, NotificationRepository>();
        services.AddScoped<IConversationRepository, ConversationRepository>();
        services.AddScoped<IConversationMessageRepository, ConversationMessageRepository>();
        services.AddScoped<IWalletRepository, WalletRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IOfficialInvoiceRepository, OfficialInvoiceRepository>();
        services.AddScoped<IPaymentRequestRepository, PaymentRequestRepository>();
        services.AddScoped<IWalletTransactionRepository, WalletTransactionRepository>();
        services.AddScoped<IWalletTransactionAuditRepository, WalletTransactionAuditRepository>();
        services.AddScoped<IRoomRepository, RoomRepository>();
        services.AddScoped<IWebinarRepository, WebinarRepository>();
        services.AddScoped<IWebinarRegistrationRepository, WebinarRegistrationRepository>();
        services.AddScoped<IRoomService, RoomService>();
        services.AddScoped<IWebinarService, WebinarService>();
        services.AddScoped<IBlogLikeRepository, BlogLikeRepository>();
        services.AddScoped<IUserRoleMappingRepository, UserRoleMappingRepository>();
        services.AddScoped<ISmsProviderRepository, SmsProviderRepository>();
        services.AddScoped<IPlanItemOptionOfSoftwareMappingRepository, PlanItemOptionOfSoftwareMappingRepository>();
        services.AddScoped<IDiscountPlanMappingsRepository, DiscountPlanMappingsRepository>();
        services.AddScoped<IDiscountUserMappingsRepository, DiscountUserMappingsRepository>();
        services.AddScoped<IDiscountPlanItemMappingsRepository, DiscountPlanItemMappingsRepository>();
        services.AddScoped<IReportageRepository, ReportageRepository>();
        services.AddScoped<IElectronicSymbolRepository, ElectronicSymbolRepository>();
        services.AddScoped<IPaymentGatewayRepository, PaymentGatewayRepository>();
        services.AddScoped<IBlogCategoryRepository, BlogCategoryRepository>();


        #endregion

        return services;
    }
}