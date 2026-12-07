using TaskjooSite.Domain.Enums.Plan;

namespace TaskjooSite.Domain.ViewModels.License;

public class ClientSidePlanViewModel
{
    public int Id { get; set; }
    public string Title { get; set; }
    public PlanType Type { get; set; }
    public bool IsFree { get; set; }
    public string? PlanIcon { get; set; }
    public ICollection<ClientSidePlanItemViewModel> PlanItems { get; set; }
}

public class ClientSideMainPagePlanViewModel
{
    public int Id { get; set; }
    public string Title { get; set; }
    public PlanType Type { get; set; }
    public bool IsFree { get; set; }
    public string? PlanIcon { get; set; }
    public Models.Plan.PlanItem PlanItem { get; set; }
}