using TaskjooSite.Domain.Enums.Plan;

namespace TaskjooSite.Domain.ViewModels.License;

public class PlanItemViewModel
{
    public int Id { get; set; }
    public byte CountOfUsers { get; set; }
    public byte CountOfGiftUsers { get; set; }
    public int Price { get; set; }
    public string AllocatedSpace { get; set; }
    public string? AdditionalInfo { get; set; }
    public int PlanId { get; set; }
    public bool IsDeleted { get; set; }
    public PlanLength PlanLength { get; set; }
}