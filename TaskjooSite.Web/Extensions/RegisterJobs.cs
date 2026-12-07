using Quartz.AspNetCore;

namespace TaskjooSite.Web.Extensions;
using Quartz;
public static class RegisterJobs
{
    public static IServiceCollection AddApplicationJobs(this IServiceCollection services)
    {
        services.AddQuartz(quartz =>
        {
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