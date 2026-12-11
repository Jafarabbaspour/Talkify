using TalkifySite.Application.Statics;
using Microsoft.Extensions.DependencyInjection;
using Polly;
using Polly.Retry;
using Polly.Timeout;

namespace TalkifySite.Ioc.PollyPipelines;

internal class VerifyPaymentPipeline
{
    internal static void Register(IServiceCollection services)
    {
        services.AddResiliencePipeline(
            ResiliencePipeLine.VerifyPipeline,
            builder =>
            {
                builder
                    .AddTimeout(TimeSpan.FromSeconds(10))
                    .AddRetry(new RetryStrategyOptions
                    {
                        MaxRetryAttempts = 1,
                        Delay = TimeSpan.FromSeconds(2),
                        BackoffType = DelayBackoffType.Exponential,
                        UseJitter = true,

                        ShouldHandle = new PredicateBuilder()
                            .Handle<HttpRequestException>()
                            .Handle<TimeoutRejectedException>()
                    });
            });
    }
}