using TaskjooSite.Domain.Enums.PaymentGateway;
using TaskjooSite.Domain.Models.Common;
using TaskjooSite.Domain.Models.Wallets;


namespace TaskjooSite.Domain.Models.PaymentGateway;

public class PaymentGateway:BaseEntity<short>
{
    #region Properties

    public string Title { get; set; }

    public string MerchantId { get; set; }

    public string TerminalId { get; set; }

    public string AdditionalData { get; set; }

    public string Image { get; set; }

    public PaymentGatewayType GatewayType { get; set; }

    public bool IsDefault { get; set; }

    #endregion

    #region Relations

    public ICollection<Wallet> WalletTransactions { get; set; }
    

    #endregion
}