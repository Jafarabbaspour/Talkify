using TalkifySite.Domain.Enums.PaymentGateway;
using TalkifySite.Domain.Models.Common;
using TalkifySite.Domain.Models.Wallets;


namespace TalkifySite.Domain.Models.PaymentGateway;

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