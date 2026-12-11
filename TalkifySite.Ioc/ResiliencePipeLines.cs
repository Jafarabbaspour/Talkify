using TalkifySite.Ioc.PollyPipelines;
using Microsoft.Extensions.DependencyInjection;

namespace TalkifySite.Ioc;

public static class ResiliencePipeLines
{
    public static IServiceCollection AddResiliencePipeLines(this IServiceCollection services)
    {
        StartPayPipeline.Register(services);
        VerifyPaymentPipeline.Register(services);
        
        return services;
    }
}