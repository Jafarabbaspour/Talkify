using Microsoft.Extensions.DependencyInjection;
using TaskjooSite.Application.Services.Implementations;
using TaskjooSite.Application.Services.Interfaces;
using TaskjooSite.Data.Repositories;
using TaskjooSite.Domain.Contracts;
using TopLearn.Domain.Contracts;


namespace TaskjooSite;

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
        services.AddScoped<ISettingService, SettingService>();
        services.AddScoped<ISmsService, SmsService>();
        services.AddScoped<ISocialMediaService, SocialMediaService>();
        services.AddScoped<ISubscribeService, SubscribeService>();
        services.AddScoped<ITargetAudienceService, TargetAudienceService>();
        services.AddScoped<ITicketMessageService, TicketMessageService>();
        services.AddScoped<ITicketPriorityService, TicketPriorityService>();
        services.AddScoped<ITicketService, TicketService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IViewRenderService, ViewRenderService>();
        services.AddScoped<IWhyUsService, WhyUsService>();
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
        services.AddScoped<ISocialMediaRepository, SocialMediaRepository>();
        services.AddScoped<ISubscribeRepository, SubscribeRepository>();
        services.AddScoped<ITargetAudienceRepository, TargetAudienceRepository>();
        services.AddScoped<ITicketMessageRepository, TicketMessageRepository>();
        services.AddScoped<ITicketPriorityRepository, TicketPriorityRepository>();
        services.AddScoped<ITicketRepository, TicketRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IWhyUsRepository, WhyUsRepository>();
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