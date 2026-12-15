using System.Net;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Http;
using TalkifySite.Application.DTOs;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Data.Context;
using TalkifySite.Domain.Enums.Captcha;
using TalkifySite.Domain.Shared;

[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace TalkifySite.Web.Tests;

/// <summary>
/// The real application against a throwaway SQL Server database built from the migrations and dropped after the run.
/// SMS, e-mail and all outgoing HttpClient calls are replaced.
/// </summary>
public sealed class AppFixture : WebApplicationFactory<Program>, IAsyncLifetime
{
    private static readonly string SqlServer =
        Environment.GetEnvironmentVariable("TALKIFY_TEST_SQL_SERVER") is { Length: > 0 } server ? server : ".";

    internal const string ClientIpHeader = "X-Test-Client-Ip";

    private readonly string _database = "TalkifySite_Test_" + Guid.NewGuid().ToString("N");

    public FakeSms Sms { get; } = new();
    public ExceptionRecorder Exceptions { get; } = new();

    public AppFixture()
    {
        // environment variables win over appsettings.json, which points at the real database
        Environment.SetEnvironmentVariable("ConnectionStrings__TalkifySiteConnectionString",
            $"Server={SqlServer};Database={_database};Trusted_Connection=true;TrustServerCertificate=true;");
        Environment.SetEnvironmentVariable("ConnectionStrings__TalkifySiteMongoDBDatabaseName", _database);
        // the "proxy" of the rate limit tests
        Environment.SetEnvironmentVariable("ReverseProxy__KnownNetworks__0", "192.0.2.0/24");
        Environment.SetEnvironmentVariable("SharedAuth__KeysPath", Path.Combine(Path.GetTempPath(), _database));
        Meetings = new MeetingHost(this);
    }

    /// <summary>The meeting app (TalkifySite.App), on the same database and sign-in keys.</summary>
    public WebApplicationFactory<TalkifySite.App.Program> Meetings { get; }

    protected override void ConfigureWebHost(IWebHostBuilder builder) => ConfigureHost(builder);

    private void ConfigureHost(IWebHostBuilder builder)
    {
        // not Development: the production error pages and headers are what gets tested
        builder.UseEnvironment("Testing");

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<ISmsService>();
            services.AddSingleton<ISmsService>(Sms);
            services.RemoveAll<IEmailSenderService>();
            services.AddSingleton<IEmailSenderService, FakeEmail>();

            services.ConfigureAll<HttpClientFactoryOptions>(options =>
                options.HttpMessageHandlerBuilderActions.Add(b => b.PrimaryHandler = new OfflineHttp()));

            // scheduled jobs change and delete data behind the tests
            foreach (var job in services.Where(s => s.ServiceType == typeof(IHostedService) &&
                         s.ImplementationType?.Namespace?.StartsWith("Quartz") == true).ToList())
                services.Remove(job);

            services.AddSingleton<IExceptionHandler>(Exceptions);
            services.AddSingleton<IStartupFilter, ClientIpStartupFilter>();
        });
    }

    public async Task InitializeAsync()
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TalkifySiteDbContext>();
        AssertThrowaway(db);
        await db.Database.MigrateAsync();
        await UseCaptchaAsync(CaptchaType.None);
    }

    /// <summary>Sets the captcha of every form, as the admin page would.</summary>
    public async Task UseCaptchaAsync(CaptchaType type)
    {
        await DbAsync(db => db.CaptchaSettings.ExecuteUpdateAsync(s => s.SetProperty(x => x.CaptchaType, type)));
        using var scope = Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<IMemoryCacheService>().FlushAsync();
    }

    /// <summary>Runs on the test database in a scope of its own.</summary>
    public async Task<T> DbAsync<T>(Func<TalkifySiteDbContext, Task<T>> action)
    {
        using var scope = Services.CreateScope();
        return await action(scope.ServiceProvider.GetRequiredService<TalkifySiteDbContext>());
    }

    private void AssertThrowaway(TalkifySiteDbContext db)
    {
        var sql = new SqlConnectionStringBuilder(db.Database.GetConnectionString());
        if (sql.InitialCatalog != _database || sql.DataSource != SqlServer)
            throw new InvalidOperationException(
                $"Refusing to run: not pointed at the throwaway database ({sql.DataSource}/{sql.InitialCatalog}).");
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        using (var scope = Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<TalkifySiteDbContext>();
            AssertThrowaway(db);
            await db.Database.EnsureDeletedAsync();

            var log = scope.ServiceProvider.GetRequiredService<MongoDB.Driver.IMongoDatabase>();
            await log.Client.DropDatabaseAsync(_database);
        }

        await Meetings.DisposeAsync();
        await base.DisposeAsync();
    }

    private sealed class MeetingHost(AppFixture site) : WebApplicationFactory<TalkifySite.App.Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder) => site.ConfigureHost(builder);
    }

    /// <summary>TestServer has no remote address, so every client would share one rate limit.</summary>
    private sealed class ClientIpStartupFilter : IStartupFilter
    {
        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
        {
            app.Use((context, nextMiddleware) =>
            {
                if (IPAddress.TryParse(context.Request.Headers[ClientIpHeader].ToString(), out var ip))
                    context.Connection.RemoteIpAddress = ip;

                return nextMiddleware(context);
            });
            next(app);
        };
    }
}

[CollectionDefinition(Name)]
public sealed class AppCollection : ICollectionFixture<AppFixture>
{
    public const string Name = "app";
}

public sealed class FakeSms : ISmsService
{
    public List<(string Mobile, string Message)> Sent { get; } = [];

    public Task<Result> SendSmsAsync(string[] mobile, string message)
    {
        foreach (var number in mobile) Sent.Add((number, message));
        return Task.FromResult(Result.Success());
    }

    public Task<Result> SendSmsAsync(string mobile, string message) => SendSmsAsync([mobile], message);

    public Task<Result> SendOtpAsync(string mobile, string code, string message) => SendSmsAsync(mobile, message);
}

public sealed class FakeEmail : IEmailSenderService
{
    public Task<Result> SendAsync(SendMailRequestDto mailRequest) => Task.FromResult(Result.Success());
}

/// <summary>No test may reach a bank, an SMS panel or any other outside address.</summary>
public sealed class OfflineHttp : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
        CancellationToken cancellationToken) =>
        Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable) { RequestMessage = request });
}

/// <summary>Remembers server exceptions, so a failing test can say what broke.</summary>
public sealed class ExceptionRecorder : IExceptionHandler
{
    private readonly List<string> _seen = [];

    public ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception,
        CancellationToken cancellationToken)
    {
        lock (_seen) _seen.Add($"{httpContext.Request.Path}: {exception.GetType().Name} {exception.Message}");
        return ValueTask.FromResult(false);
    }

    public string Describe()
    {
        lock (_seen) return string.Join("\n", _seen.TakeLast(3));
    }
}
