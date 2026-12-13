using TalkifySite.Domain.Enums.Api;
using TalkifySite.Domain.Models.Common;

namespace TalkifySite.Domain.Models.Api;

/// <summary>A site owner asking to run the webinar app on their own site.</summary>
public class ApiRequest : BaseEntity
{
    public ApiPlanType Plan { get; set; }
    public string Mobile { get; set; } = null!;
    /// <summary>Empty when the visitor was not signed in.</summary>
    public int? UserId { get; set; }
    public string UserDescription { get; set; } = null!;
    public ApiRequestStatus ApiRequestStatus { get; set; }
    public long? ContractAmount { get; set; }
    public string? ContractDetails { get; set; }
    public string? Note { get; set; }
    public string? SmsText { get; set; }
    /// <summary>The admin who wrote the note.</summary>
    public int? AdminId { get; set; }
}
