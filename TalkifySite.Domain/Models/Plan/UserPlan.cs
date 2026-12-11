using TalkifySite.Domain.Models.Common;

namespace TalkifySite.Domain.Models.Plan;

/// <summary>Which plan item a user holds and for how long. No active row means the free plan.</summary>
public class UserPlan : BaseEntity
{
    public int UserId { get; set; }
    public int PlanItemId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }

    public User.User User { get; set; } = null!;
    public PlanItem PlanItem { get; set; } = null!;
}
