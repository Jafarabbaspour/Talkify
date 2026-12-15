using TalkifySite.Application.Strategies.Payment.Implementations.FinalizePayment;
using TalkifySite.Application.Strategies.Payment.Implementations.PaymentGateway;
using TalkifySite.Application.Strategies.Payment.Interface;
using TalkifySite.Domain.Enums.Payment;
using TalkifySite.Domain.Enums.PaymentGateway;
using Microsoft.Extensions.DependencyInjection;

namespace TalkifySite.Ioc;

public static class PaymentGatewaysDiContainer
{
    public static IServiceCollection AddPaymentStrategies(this IServiceCollection services)
    {
        // Gateway Strategies
        services.AddKeyedScoped<IPaymentGatewayStrategy, NovinoPayGatewayStrategy>(
            nameof(PaymentGatewayType.Novino));
        
        services.AddHttpClient(nameof(NovinoPayGatewayStrategy), client =>
        {
            client.BaseAddress = new Uri("https://api.novinopay.com/payment/ipg/v2/");
        });
        
        services.AddKeyedScoped<IPaymentGatewayStrategy, ZarinPalPaymentGatewayStrategy>(
            nameof(PaymentGatewayType.Zarinpal));

        services.AddKeyedScoped<IPaymentGatewayStrategy, PasargadPaymentGatewayStrategy>(
            nameof(PaymentGatewayType.PasargadBank));

        services.AddHttpClient(nameof(PasargadPaymentGatewayStrategy));

        services.AddKeyedScoped<IPaymentGatewayStrategy, MelliPaymentGatewayStrategy>(
            nameof(PaymentGatewayType.MeliBank));

        services.AddHttpClient(nameof(MelliPaymentGatewayStrategy), client =>
        {
            client.BaseAddress = new Uri("https://sadad.shaparak.ir/");
        });

        services.AddKeyedScoped<IPaymentGatewayStrategy, ZibalPaymentGatewayStrategy>(
            nameof(PaymentGatewayType.Zibal));

        services.AddHttpClient(nameof(ZibalPaymentGatewayStrategy), client =>
        {
            client.BaseAddress = new Uri("https://gateway.zibal.ir/");
        });

        // Finalize Payment Strategies
        services.AddKeyedScoped<IFinalizePaymentStrategy, FinalizeWalletChargeStrategy>(
            nameof(PaymentRequestType.Wallet).ToLowerInvariant());
        
        services.AddKeyedScoped<IFinalizePaymentStrategy, OrderFinalizePaymentStrategy>(
            nameof(PaymentRequestType.Order).ToLowerInvariant());

        // the same checks and wallet charge as an order; only what is bought differs
        services.AddKeyedScoped<IFinalizePaymentStrategy, OrderFinalizePaymentStrategy>(
            nameof(PaymentRequestType.OfficialInvoice).ToLowerInvariant());

        return services;
    }
}