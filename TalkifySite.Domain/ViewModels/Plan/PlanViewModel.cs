using TalkifySite.Domain.Enums.Plan;

namespace TalkifySite.Domain.ViewModels.License;

public class PlanViewModel
{
    public int Id { get; set; }
    public string Title { get; set; }
    public PlanType Type { get; set; }
    public PlanProduct Product { get; set; }
    public bool IsFree { get; set; }
    public bool IsDeleted { get; set; }
    public string? PlanIcon { get; set; }
}