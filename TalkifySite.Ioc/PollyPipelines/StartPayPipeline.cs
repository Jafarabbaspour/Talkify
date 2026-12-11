using TalkifySite.Application.Statics;
using Microsoft.Extensions.DependencyInjection;
using Polly;

namespace TalkifySite.Ioc.PollyPipelines;

internal class StartPayPipeline
{
    internal static void Register(IServiceCollection services)
    {
        services.AddResiliencePipeline(
            ResiliencePipeLine.StartPayPipeline,
            builder => { builder.AddTimeout(TimeSpan.FromSeconds(10)); });
    }
}