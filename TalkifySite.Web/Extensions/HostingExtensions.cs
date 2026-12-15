using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.SignalR;
using System.Text.Encodings.Web;
using TalkifySite.Ioc;
using System.Text.Unicode;
using TalkifySite.Application.Cache;
using TalkifySite.Application.Statics;
using TalkifySite.Data.Context;
using TalkifySite.Web.ActionFilters;
using TalkifySite.Web.Configurations;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;
using Serilog;
using Serilog.Events;
using tusdotnet.Interfaces;
using tusdotnet.Stores;

namespace TalkifySite.Web.Extensions;

internal static class HostingExtensions
{
    #region Serivces

    internal static WebApplication AddApplicationServices(this WebApplicationBuilder builder)
    {
        builder.Services
            .AddControllersWithViews()
            .AddMvcOptions(options =>
            {
                options.Filters.Add<SanitizeActionFilter>();
                Helpers.PersianValidationMessages.Apply(options);
            });

        builder.Configuration.GetSection("SiteTools").Get<SiteTools>();
        builder.Configuration.GetSection("FilePaths").Get<FilePaths>();
        // bank keys are secrets: put the real values in user-secrets or environment variables
        builder.Configuration.GetSection("Pasargad").Get<PasargadStatics>();
        builder.Configuration.GetSection("Melli").Get<MelliStatics>();

        builder.Services.AddSingleton<TusChunkConfigurations>(TusChunkConfigurationStatic.TusChunkConfigurations);
        builder.Services.AddSingleton<ITusStore>(sp =>
        {
            var tusStorePath = Path.Combine(Directory.GetCurrentDirectory(),
                TusChunkConfigurationStatic.TusChunkConfigurations.UploadChunksPath);
            return new TusDiskStore(tusStorePath);
        });


        builder.Services.AddEasyCaching(options => options.UseInMemory(CacheProviders.InMemoryCachingProviderName))
            .AddApplicationAuthentication()
            .AddApplicationJobs();

        // the meeting app (TalkifySite.App) is another host and reads this site's sign-in cookie: same keys, same name
        builder.Services.AddDataProtection()
            .SetApplicationName("TalkifySite")
            .PersistKeysToFileSystem(new DirectoryInfo(Path.GetFullPath(
                builder.Configuration["SharedAuth:KeysPath"] ?? "../keys", builder.Environment.ContentRootPath)));
        if (builder.Configuration["SharedAuth:CookieDomain"] is { Length: > 0 } cookieDomain)
            builder.Services.Configure<CookieAuthenticationOptions>(CookieAuthenticationDefaults.AuthenticationScheme,
                options => options.Cookie.Domain = cookieDomain);

        #region Add db context

        builder.Services.AddDbContext<TalkifySiteDbContext>(options =>
        {
            options.UseSqlServer(builder.Configuration.GetConnectionString("TalkifySiteConnectionString"));
        });


        // MongoDB holds the admin activity log. A short timeout: if it is down, admin pages must not hang.
        var mongoSettings = MongoClientSettings.FromConnectionString(
            builder.Configuration.GetConnectionString("TalkifySiteMongoDBConnectionString"));
        mongoSettings.ServerSelectionTimeout = mongoSettings.ConnectTimeout = TimeSpan.FromSeconds(3);
        var mongoDatabase = new MongoClient(mongoSettings).GetDatabase(
            builder.Configuration.GetConnectionString("TalkifySiteMongoDBDatabaseName"));

        builder.Services.AddSingleton(mongoDatabase);
        builder.Services.AddDbContext<TalkifySiteMongoDbContext>(options =>
            options.UseMongoDB(mongoDatabase.Client, mongoDatabase.DatabaseNamespace.DatabaseName));
        builder.Services.AddHostedService<TalkifySite.Web.BackgroundServices.UserActivityIndexes>();

        #endregion

        #region Config encoder

        builder.Services.AddSingleton(
            HtmlEncoder.Create(allowedRanges: new[]
            {
                UnicodeRanges.BasicLatin,
                UnicodeRanges.Arabic
            }));

        #endregion

        #region Config serilog

        builder.Logging.ClearProviders().AddSerilog();

        Log.Logger = new LoggerConfiguration()
            .Enrich.WithMachineName()
            .WriteTo.Logger(lc => lc
                .Filter.ByIncludingOnly(s => s.Level == LogEventLevel.Information)
                .WriteTo.File(
                    path: "Logs/log-info-.txt",
                    rollingInterval: RollingInterval.Day,
                    outputTemplate:
                    "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
            )
            .WriteTo.Logger(lc => lc
                .Filter.ByIncludingOnly(s => s.Level == LogEventLevel.Warning)
                .WriteTo.File(
                    path: "Logs/log-warning-.txt",
                    rollingInterval: RollingInterval.Day,
                    outputTemplate:
                    "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
            )
            .WriteTo.Logger(lc => lc
                .Filter.ByIncludingOnly(s => s.Level == LogEventLevel.Error)
                .WriteTo.File(
                    path: "Logs/log-error-.txt",
                    rollingInterval: RollingInterval.Day,
                    outputTemplate:
                    "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
            )
            .WriteTo.Logger(lc => lc
                .Filter.ByIncludingOnly(s => s.Level == LogEventLevel.Fatal)
                .WriteTo.File(
                    path: "Logs/log-fatal-.txt",
                    rollingInterval: RollingInterval.Day,
                    outputTemplate:
                    "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
            )
            // .WriteTo.MongoDB(
            //     database: mongoClient,
            //     collectionName: "ApplicationLogs")
            .CreateLogger();

        Serilog.Debugging.SelfLog.Enable(Console.WriteLine);

        builder.Host.UseSerilog();

        #endregion

        builder.Services.AddSignalR(options => HubOptionsExtensions.AddFilter<TalkifySite.Web.Hubs.HubRateLimitFilter>(options));
        builder.Services.AddScoped<TalkifySite.Application.Services.Interfaces.IAdminNotifier, TalkifySite.Web.Hubs.AdminHub.Notifier>();
        builder.Services.AddScoped<TalkifySite.Application.Services.Interfaces.ISupportChatNotifier, TalkifySite.Web.Hubs.SupportHub.Notifier>();
        builder.Services.AddSession(options => options.Cookie.SecurePolicy = CookieSecurePolicy.Always);
        builder.WebHost.ConfigureKestrel(options => options.AddServerHeader = false);
        builder.Services
            .AddApplicationRateLimiting(builder.Configuration)
            .AddApplicationForwardedHeaders(builder.Configuration);
        builder.Services.RegisterServices()
            .AddHttpClientFactories();

        builder.Services.AddResumingFileResult();

        builder.Services.AddHttpClient();
        builder.Services.Configure<TalkifySite.Application.Options.LiveKitOptions>(builder.Configuration.GetSection(TalkifySite.Application.Options.LiveKitOptions.Section));
        builder.Services.AddPaymentResilience().AddPaymentStrategies();
        builder.Services.Configure<TalkifySite.Application.Options.MeetingOptions>(builder.Configuration.GetSection(TalkifySite.Application.Options.MeetingOptions.Section));

        builder.Services.Configure<TalkifySite.Application.Options.RecordingOptions>(o =>
            o.Root = Path.GetFullPath(builder.Configuration["Recordings:Root"] ?? "App_Data/recordings",
                builder.Environment.ContentRootPath));

        return builder.Build();
    }

    #endregion

    #region Pipelines

    internal static void UseApplicationPipelines(this WebApplication app)
    {
        // first: everything after it must see the visitor's real address and scheme
        app.UseForwardedHeaders();

        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/server-error");
            app.UseHsts();
        }
        else
        {
            app.UseDeveloperExceptionPage();
        }

        app.UseSession();

        app.UseHttpsRedirection();

        app.UseMiddleware<ExceptionHandlerMiddleware>();

        // 404 / 403 with an empty response show our own pages (ErrorController)
        app.UseStatusCodePagesWithReExecute("/error/{0}");

        // SEO redirects, renamed pages and response headers; before routing and static files
        app.UseMiddleware<TalkifySite.Web.Middlewares.SeoMiddleware>();

        app.UseStaticFiles();

        app.UseRouting();

        app.UseAuthentication();

        // after authentication, so a signed-in user is counted by id
        app.UseRateLimiter();

        // before authorization, so refused admin requests are recorded too
        app.UseMiddleware<TalkifySite.Web.Middlewares.UserActivityMiddleware>();

        app.UseAuthorization();

        // the resumable upload endpoint (/chunked-files) is not mapped: nothing on the site calls it, and it let
        // anonymous visitors write a file to any path. to bring it back, require a permission and build the
        // target path on the server (see TusChunkUploadExtensions)

        // Enables attribute routing
        app.MapControllers();
        app.MapHub<TalkifySite.Web.Hubs.AdminHub>("/hubs/admin");
        app.MapHub<TalkifySite.Web.Hubs.SupportHub>("/hubs/support");

        // meeting screens live in TalkifySite.App. Shared links, and the /m/... links of the panel and of stored
        // notifications, keep working
        var appUrl = (app.Configuration["AppUrl"] ?? throw new InvalidOperationException("AppUrl is not set")).TrimEnd('/');
        foreach (var prefix in new[] { "m", "r", "w" })
            app.MapGet($"/{prefix}/{{**rest}}",
                (HttpRequest request) => Results.Redirect(appUrl + request.Path + request.QueryString));

        app.MapControllerRoute(
            name: "areas",
            pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}");
    }
    
    #endregion
}

