using TalkifySite.Domain.Enums.Payment;
using TalkifySite.Domain.ViewModels.Common;

namespace TalkifySite.Domain.ViewModels.PaymentRequest;

public class AdminFilterPaymentRequestsViewModel : BasePaging<AdminPaymentRequestViewModel>
{
    public string? TrackingCode { get; set; }
    public int? UserId { get; set; }
    public short? GatewayId { get; set; }
    public PaymentRequestType? Type { get; set; }
    public bool? Payed { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}