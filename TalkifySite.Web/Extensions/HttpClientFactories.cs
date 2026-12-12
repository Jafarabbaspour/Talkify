using TalkifySite.Application.Services.Implementations;
using TalkifySite.Application.Services.Interfaces;
namespace TalkifySite.Web.Extensions;

internal static class HttpClientFactories
{
    internal static IServiceCollection AddHttpClientFactories(this IServiceCollection services)
    {
        services.AddHttpClient<ICaptchaService, CaptchaService>(client => client.Timeout = TimeSpan.FromSeconds(10));
     
        return services;
    }
}