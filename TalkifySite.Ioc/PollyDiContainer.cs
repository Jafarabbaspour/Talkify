using TalkifySite.Application.Statics;
using TalkifySite.Domain.Enums.Payment;
using Microsoft.Extensions.DependencyInjection;
using Polly;

namespace TalkifySite.Ioc;

public static class PollyDiContainer
{
    public static IServiceCollection AddPaymentResilience(this IServiceCollection services)
    {
        services.AddResiliencePipeline(
            ResiliencePipeLine.StartPayPipeline,
            builder => { });

        services.AddResiliencePipeline(
            ResiliencePipeLine.VerifyPipeline,
            builder => { });

        return services;
    }
}