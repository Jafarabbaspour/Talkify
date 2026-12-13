using TalkifySite.Domain.Enums.Plan;

namespace TalkifySite.Domain.ViewModels.License;

public class ClientSidePlanViewModel
{
    public int Id { get; set; }
    public string Title { get; set; }
    public PlanType Type { get; set; }
    public PlanProduct Product { get; set; }
    public bool IsFree { get; set; }
    public string? PlanIcon { get; set; }
    public string? ShortDescription { get; set; }
    public bool IsRecommended { get; set; }
    public string? Highlights { get; set; }
    /// <summary>Highlights, one feature per line.</summary>
    public string[] HighlightLines => Highlights?.Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries) ?? [];
    public ICollection<ClientSidePlanItemViewModel> PlanItems { get; set; }
}