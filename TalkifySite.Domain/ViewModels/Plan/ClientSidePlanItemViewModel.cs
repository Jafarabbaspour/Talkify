using TalkifySite.Domain.Enums.Plan;

namespace TalkifySite.Domain.ViewModels.License;

public class ClientSidePlanItemViewModel
{
    public int Id { get; set; }
    public int CountOfUsers { get; set; }
    public byte CountOfGiftUsers { get; set; }
    public long Price { get; set; }
    public string AllocatedSpace { get; set; }
    public string? AdditionalInfo { get; set; }
    public int PlanId { get; set; }
    public PlanLength PlanLength { get; set; }
    public int MaxCameras { get; set; }
    /// <summary>What the automatic discounts take off right now.</summary>
    public decimal DiscountAmount { get; set; }
    public ICollection<ClientSidePlanOptionViewModel> PlanItemOptions { get; set; }

}