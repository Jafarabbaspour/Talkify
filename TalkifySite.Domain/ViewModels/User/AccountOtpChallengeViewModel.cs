namespace TalkifySite.Domain.ViewModels.Client.User;

public class AccountOtpChallengeViewModel
{
    public int UserId { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public DateTime ActiveCodeExpireTime { get; set; }
}
