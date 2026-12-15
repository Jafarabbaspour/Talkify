using Quartz.AspNetCore;

namespace TalkifySite.Web.Extensions;
using Quartz;
public static class RegisterJobs
{
    public static IServiceCollection AddApplicationJobs(this IServiceCollection services)
    {
        services.AddQuartz(quartz =>
        {
            var invoices = new JobKey("GenerateOfficialInvoices");
            quartz.AddJob<TalkifySite.Web.Jobs.GenerateOfficialInvoicesJob>(o => o.WithIdentity(invoices));
            // 01:30 every night, server local time
            quartz.AddTrigger(t => t.ForJob(invoices).WithIdentity("GenerateOfficialInvoicesTrigger")
                .WithCronSchedule("0 30 1 * * ?"));

            // var getUsdPriceJobKey = new JobKey("GetUsdPriceJobKey");
            // quartz.AddJob<UsdPriceJob>(getUsdPriceJobKey);
            // quartz.AddTrigger(c =>
            //     c.StartNow()
            //         .ForJob(getUsdPriceJobKey)
            //         .WithIdentity("GetUsdPriceJobIdentity")
            //         .WithCronSchedule("0 0/10 * * * ?")); // هر ۱۰ دقیقه یک بار
            //
            // quartz.AddTrigger(c =>
            //     c.StartNow()
            //         .ForJob(getUsdPriceJobKey)
            //         .WithIdentity("GetUsdPriceJobIdentity")
            //         .WithSimpleSchedule(x => x
            //             .WithIntervalInMinutes(10)
            //             .RepeatForever()));
        });
        
    
        services.AddQuartzServer(options => options.WaitForJobsToComplete = true);

        return services;
    }
}