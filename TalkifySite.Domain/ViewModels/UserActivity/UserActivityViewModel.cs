namespace TalkifySite.Domain.ViewModels.UserActivity;

public class UserActivityViewModel
{
    public string Id { get; set; }
    public DateTime CreatedDate { get; set; }
    public string? Description { get; set; }
    public int? UserId { get; set; }
    /// <summary>Name and mobile of the account, read from the site database when the page is shown.</summary>
    public string? UserName { get; set; }
    public string? IpAddress { get; set; }
    public string? Method { get; set; }
    public int StatusCode { get; set; }
    public bool IsBot { get; set; }
    public string? BotName { get; set; }
}
