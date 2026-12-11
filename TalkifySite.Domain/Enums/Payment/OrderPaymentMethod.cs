namespace TalkifySite.Domain.Enums.Payment;

public enum OrderPaymentMethod : byte
{
    Wallet = 1,
    Gateway = 2,
    Combined = 3
}