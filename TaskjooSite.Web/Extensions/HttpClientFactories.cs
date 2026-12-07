

namespace TaskjooSite.Web.Extensions;

internal static class HttpClientFactories
{
    internal static IServiceCollection AddHttpClientFactories(this IServiceCollection services)
    {
        // services.AddHttpClient<ICaptchaService , CaptchaService>(client =>
        // {
        //     client.BaseAddress = new ("https://www.google.com/recaptcha/api/");
        // });
     
        return services;
    }
}