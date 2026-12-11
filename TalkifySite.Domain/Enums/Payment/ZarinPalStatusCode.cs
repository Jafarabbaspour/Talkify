namespace TalkifySite.Domain.Enums.Payment;

public enum ZarinPalStatusCode
{
    
    ValidationError = -9,
    InvalidTerminal = -10,
    InactiveTerminal = -11,
    TooManyAttempts = -12,
    TerminalLimitReached = -13,
    CallbackDomainMismatch = -14,
    SuspendedTerminal = -15,
    InvalidTerminalUserLevel = -16,
    BlueLevelRestriction = -17,
    ReferrerDomainMismatch = -18,
    TerminalTransactionsBanned = -19,

    FloatingWagesNotAllowed = -30,
    DefaultBankAccountRequired = -31,
    FloatingWagesAmountExceeded = -32,
    InvalidFloatingWagesPercentage = -33,
    FixedWagesAmountExceeded = -34,
    MaximumWagesRecipientsExceeded = -35,
    MinimumFloatingWageAmount = -36,
    InactiveWageIban = -37,
    WageIbanNotConfigured = -38,
    WageError = -39,
    InvalidExpireIn = -40,
    MaximumPaymentAmountExceeded = -41,

    VerifyAmountMismatch = -50,
    PaymentFailed = -51,
    UnexpectedVerifyError = -52,
    MerchantMismatch = -53,
    InvalidAuthority = -54,
    PaymentRequestNotFound = -55,

    ReverseNotAllowed = -60,
    TransactionNotSuccessful = -61,
    TerminalIpNotConfigured = -62,
    ReverseTimeExpired = -63,

    Success = 100,
    AlreadyVerified = 101
}