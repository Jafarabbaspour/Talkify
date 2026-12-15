using TalkifySite.Domain.Enums.PaymentGateway;
using TalkifySite.Domain.Models.Common;


namespace TalkifySite.Domain.Models.PaymentGateway;

public class PaymentGateway:BaseEntity<short>
{
    #region Properties

    public string Title { get; set; }

    public string MerchantId { get; set; }

    public string TerminalId { get; set; }

    public string Image { get; set; }

    public PaymentGatewayType GatewayType { get; set; }

    public bool IsDefault { get; set; }

    public bool IsActive { get; set; }

    #endregion

    #region Relations


    public ICollection<PaymentRequest.PaymentRequest> PaymentRequests { get; set; }
        = new List<PaymentRequest.PaymentRequest>();    

    #endregion
}