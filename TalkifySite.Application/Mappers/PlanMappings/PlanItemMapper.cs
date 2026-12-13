using TalkifySite.Domain.Models.Plan;
using TalkifySite.Domain.ViewModels.License;
namespace TalkifySite.Application.Mappers.PlanMappings;

public static class PlanItemMapper
{
    #region Admin

    public static PlanItemViewModel MapToAdminPlanItemViewModel(this PlanItem model) =>
        new()
        {
            Id = model.Id,
            Price =model.Price,
            AdditionalInfo = model.AdditionalInfo,
            AllocatedSpace = model.AllocatedSpace,
            PlanId = model.PlanId,
            CountOfUsers = model.CountOfUsers,
            CountOfGiftUsers = model.CountOfGiftUsers,
            IsDeleted = model.IsDeleted,
            PlanLength = model.PlanLength,
            MaxCameras = model.MaxCameras,
            PlanTitle = model.Plan?.Title
        };

    public static PlanItem MapToPlanItem(this CreatePlanItemViewModel model) =>
        new()
        {
            Price = model.Price,
            AdditionalInfo = model.AdditionalInfo,
            AllocatedSpace = model.AllocatedSpace,
            PlanId = model.PlanId,
            CountOfUsers = model.CountOfUsers,
            CountOfGiftUsers = model.CountOfGiftUsers,
            StorageMb = model.StorageMb,
            MaxMeetingMinutes = model.MaxMeetingMinutes,
            MaxCameras = model.MaxCameras,
            PlanLength = model.PlanLength
            
        };

    public static UpdatePlanItemViewModel MapToAdminUpdatePlanItemViewModel(this PlanItem model) =>
        new()
        {
            Id = model.Id,
            Price = model.Price,
            AdditionalInfo = model.AdditionalInfo,
            AllocatedSpace = model.AllocatedSpace,
            PlanId = model.PlanId,
            CountOfUsers = model.CountOfUsers,
            CountOfGiftUsers = model.CountOfGiftUsers,
            StorageMb = model.StorageMb,
            MaxMeetingMinutes = model.MaxMeetingMinutes,
            MaxCameras = model.MaxCameras,
            PlanLength = model.PlanLength
            
        };

    public static void UpdatePlanItem(this PlanItem model, UpdatePlanItemViewModel viewModel)
    {
        model.Price = viewModel.Price;
        model.AdditionalInfo = viewModel.AdditionalInfo;
        model.AllocatedSpace = viewModel.AllocatedSpace;
        model.CountOfUsers = viewModel.CountOfUsers;
        model.CountOfGiftUsers = viewModel.CountOfGiftUsers;
        model.StorageMb = viewModel.StorageMb;
        model.MaxMeetingMinutes = viewModel.MaxMeetingMinutes;
        model.PlanLength = viewModel.PlanLength;
        model.MaxCameras = viewModel.MaxCameras;
    }

    #endregion

    #region Client

    public static PlanItemViewModel MapToClientPlanItemViewModel(this PlanItem model) =>
        new()
        {
            Id = model.Id,
            Price = model.Price,
            AdditionalInfo = model.AdditionalInfo,
            AllocatedSpace = model.AllocatedSpace,
            PlanId = model.PlanId,
            CountOfUsers = model.CountOfUsers,
            CountOfGiftUsers = model.CountOfGiftUsers,
            PlanLength = model.PlanLength
        };

    #endregion
}