namespace TalkifySite.Domain.ViewModels.Client.User;

public class AuthenticateUserViewModel
{
    public int UserId { get; set; }
    public string Mobile { get; set; }
    public string FullName { get; set; }
    public string SessionStamp { get; set; }
}