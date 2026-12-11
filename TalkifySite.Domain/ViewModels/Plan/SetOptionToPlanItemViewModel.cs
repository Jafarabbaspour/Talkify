namespace TalkifySite.Domain.ViewModels.PlanItem;

public class SetOptionToPlanItemViewModel
{
    public int ItemId { get; set; }

    public string? PlanItemOptionIds { get; set; }
    /// <summary>Option id to comparison-table text.</summary>
    public Dictionary<int, string?> Values { get; set; } = [];
}