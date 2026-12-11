namespace TalkifySite.Domain.Enums.Payment;

public enum NovinoStatus
{
    Success = 100,
    AlreadyVerified = 101,

    GeneralError = -1,

    InvalidMerchant = -101,
    InvalidServerIp = -102,
    InvalidCallbackUrl = -103,
    InvalidAmount = -104,
    AmountExceededLimit = -105,
    InvalidCardNumber = -106,
    InvalidDestinationWebService = -107,
    TransactionCreationFailed = -108,
    InvalidAuthority = -109,
    VerifyAmountMismatch = -110,
    WaitingForPayment = -111,
    UnsuccessfulTransaction = -112,
    VerificationExpired = -113,
    TransactionRefunded = -114,
    PaymentSessionExpired = -115,
    BankVerificationFailed = -116,
    CardNumberRequired = -117
}