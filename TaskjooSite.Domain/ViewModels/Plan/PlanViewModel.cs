using TaskjooSite.Domain.Enums.Plan;

namespace TaskjooSite.Domain.ViewModels.License;

public class PlanViewModel
{
    public int Id { get; set; }
    public string Title { get; set; }
    public PlanType Type { get; set; }
    public bool IsFree { get; set; }
    public bool IsDeleted { get; set; }
    public string? PlanIcon { get; set; }
}