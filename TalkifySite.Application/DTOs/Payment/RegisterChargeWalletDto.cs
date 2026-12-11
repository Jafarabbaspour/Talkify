namespace TalkifySite.Application.DTOs.Payment;

public class RegisterChargeWalletDto
{
    public Guid PaymentRequestId { get; set; }
    public int? UserId { get; set; }
}

