namespace TalkifySite.Application.Statics;

/// <summary>Bound from the "Pasargad" section of appsettings. UserName and Password are secrets.</summary>
public class PasargadStatics
{
    public static string GetTokenUrl { get; set; } = "https://pep.shaparak.ir/dorsa1/token/getToken";

    public static string PurchaseUrl { get; set; } = "https://pep.shaparak.ir/dorsa1/api/payment/purchase";

    public static string InquiryRequest { get; set; } = "https://pep.shaparak.ir/dorsa1/api/payment/payment-inquiry";

    public static string ConfirmTransaction { get; set; } = "https://pep.shaparak.ir/dorsa1/api/payment/confirm-transactions";

    public static string UserName { get; set; } = string.Empty;

    public static string Password { get; set; } = string.Empty;
}
