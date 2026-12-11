using TalkifySite.Domain.Models.Common;

namespace TalkifySite.Domain.Models.Meeting;

/// <summary>An event with public registration. Its live part is a Meeting of type Webinar where only the host publishes.</summary>
public class Webinar : BaseEntity
{
    public int OwnerUserId { get; set; }
    public int MeetingId { get; set; }
    public string Speaker { get; set; } = null!;
    public string? Topics { get; set; }
    /// <summary>Most people who may register. Never above the host's plan capacity.</summary>
    public int Capacity { get; set; }

    public User.User OwnerUser { get; set; } = null!;
    public Meeting Meeting { get; set; } = null!;
    public ICollection<WebinarRegistration> Registrations { get; set; } = [];
}

public class WebinarRegistration : BaseEntity
{
    public int WebinarId { get; set; }
    public string Name { get; set; } = null!;
    public string Mobile { get; set; } = null!;
    public string? Email { get; set; }
    /// <summary>Secret kept in a cookie: proves this browser registered. Never shown.</summary>
    public Guid Key { get; set; }
    public bool Attended { get; set; }

    public Webinar Webinar { get; set; } = null!;
}
