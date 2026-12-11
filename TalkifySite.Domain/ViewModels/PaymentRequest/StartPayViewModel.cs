using TalkifySite.Domain.ViewModels.Admin.User;

namespace TalkifySite.Domain.ViewModels.PaymentRequest;

public class StartPayViewModel
{
    public ClientPaymentRequestViewModel PaymentRequest { get; set; }

    public AdminUserViewModel UserDetails { get; set; }
}