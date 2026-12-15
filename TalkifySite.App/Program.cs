using System.Text.Encodings.Web;
using System.Text.Unicode;
using EasyCaching.Core;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;
using Quartz;
using Quartz.AspNetCore;
using Serilog;
using TalkifySite.App.ActionFilters;
using TalkifySite.App.Extensions;
using TalkifySite.App.Jobs;
using TalkifySite.Application.Cache;
using TalkifySite.Application.Options;
using TalkifySite.Application.Services.Implementations;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Application.Statics;
using TalkifySite.Data.Context;
using TalkifySite.Ioc;

namespace TalkifySite.App;

// not top-level statements: the site already has a global Program, and the tests start both hosts
public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var configuration = builder.Configuration;
        var root = builder.Environment.ContentRootPath;

        builder.Services.AddSerilog(log => log
            .MinimumLevel.Information()
            .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)
            .WriteTo.Console()
            .WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day));

        builder.Services.AddControllersWithViews().AddMvcOptions(options =>
        {
            options.Filters.Add<SanitizeActionFilter>();
            Helpers.PersianValidationMessages.Apply(options);
        });
        builder.Services.AddSingleton(HtmlEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Arabic));

        configuration.GetSection("SiteTools").Get<SiteTools>();
        configuration.GetSection("FilePaths").Get<FilePaths>();

        // sign-in happens on the site; these settings let this host read the site's cookie
        builder.Services.AddDataProtection()
            .SetApplicationName("TalkifySite")
            .PersistKeysToFileSystem(new DirectoryInfo(Path.GetFullPath(configuration["SharedAuth:KeysPath"] ?? "../keys", root)));
        builder.Services.AddApplicationAuthentication(configuration);

        builder.Services.AddDbContext<TalkifySiteDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("TalkifySiteConnectionString")));
        // the shared service registrations include the activity log, which lives in MongoDB
        var mongo = new MongoClient(configuration.GetConnectionString("TalkifySiteMongoDBConnectionString"))
            .GetDatabase(configuration.GetConnectionString("TalkifySiteMongoDBDatabaseName"));
        builder.Services.AddSingleton(mongo);
        builder.Services.AddDbContext<TalkifySiteMongoDbContext>(options =>
            options.UseMongoDB(mongo.Client, mongo.DatabaseNamespace.DatabaseName));

        builder.Services.AddEasyCaching(options => options.UseInMemory(CacheProviders.InMemoryCachingProviderName));
        builder.Services.RegisterServices();
        builder.Services.AddPaymentResilience().AddPaymentStrategies();
        builder.Services.AddHttpClient();
        builder.Services.AddHttpClient<ICaptchaService, CaptchaService>(client => client.Timeout = TimeSpan.FromSeconds(10));
        builder.Services.AddScoped<IAdminNotifier, NoLivePush>();
        builder.Services.AddScoped<ISupportChatNotifier, NoLivePush>();

        builder.Services.Configure<LiveKitOptions>(configuration.GetSection(LiveKitOptions.Section));
        builder.Services.Configure<MeetingOptions>(configuration.GetSection(MeetingOptions.Section));
        // the site lists and deletes these files, so both hosts must name the same folder
        builder.Services.Configure<RecordingOptions>(o => o.Root = Path.GetFullPath(
            configuration["Recordings:Root"] ?? "../TalkifySite.App/App_Data/recordings", root));

        // runs here only: two hosts running it would close meetings and send reminders twice
        builder.Services.AddQuartz(quartz =>
        {
            var endMeetings = new JobKey("EndExpiredMeetings");
            quartz.AddJob<EndExpiredMeetingsJob>(o => o.WithIdentity(endMeetings));
            quartz.AddTrigger(t => t.ForJob(endMeetings).WithIdentity("EndExpiredMeetingsTrigger")
                .WithSimpleSchedule(x => x.WithIntervalInMinutes(1).RepeatForever()));
        });
        builder.Services.AddQuartzServer(options => options.WaitForJobsToComplete = true);

        builder.WebHost.ConfigureKestrel(options => options.AddServerHeader = false);
        builder.Services.AddApplicationRateLimiting(configuration).AddApplicationForwardedHeaders(configuration);

        var app = builder.Build();

        app.UseForwardedHeaders();
        if (app.Environment.IsDevelopment()) app.UseDeveloperExceptionPage();
        else
        {
            app.UseExceptionHandler("/server-error");
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseStatusCodePagesWithReExecute("/error/{0}");
        app.UseSecurityHeaders();
        app.UseStaticFiles();
        app.UseRouting();
        app.UseAuthentication();
        app.UseRateLimiter();
        app.UseAuthorization();
        app.MapControllers();

        app.Run();
    }
}
