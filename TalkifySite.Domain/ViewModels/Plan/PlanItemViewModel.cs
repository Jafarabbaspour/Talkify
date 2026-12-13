using TalkifySite.Domain.Enums.Plan;

namespace TalkifySite.Domain.ViewModels.License;

public class PlanItemViewModel
{
    public int Id { get; set; }
    public int CountOfUsers { get; set; }
    public byte CountOfGiftUsers { get; set; }
    public long Price { get; set; }
    public string AllocatedSpace { get; set; }
    public string? AdditionalInfo { get; set; }
    public int PlanId { get; set; }
    public bool IsDeleted { get; set; }
    public PlanLength PlanLength { get; set; }
    public int MaxCameras { get; set; }
    public string? PlanTitle { get; set; }
}