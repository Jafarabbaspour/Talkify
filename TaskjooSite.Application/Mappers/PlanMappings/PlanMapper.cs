using TaskjooSite.Domain.Enums.Plan;
using TaskjooSite.Domain.Models.Plan;
using TaskjooSite.Domain.ViewModels.License;

namespace TaskjooSite.Application.Mappers.PlanMappings;

public static class PlanMapper
{
    #region Admin

    public static PlanViewModel MapToAdminPlanViewModel(this Plan model) =>
        new()
        {
            Id = model.Id,
            Title = model.Title,
            IsFree = model.IsFree,
            Type = model.Type,
            IsDeleted = model.IsDeleted
        };

    public static Plan MapToPlan(this CreatePlanViewModel model) =>
        new()
        {
            Title = model.Title,
            IsFree = model.PricingType == PricingType.Free ,
            Type = model.Type,
            PlanIcon = model.PlanIcon
        };

    public static UpdatePlanViewModel MapToAdminUpdatePlanViewModel(this Plan model) =>
        new()
        {
            Id = model.Id,
            Title = model.Title,
            PricingType = model.IsFree ? PricingType.Free : PricingType.Paid,
            Type = model.Type,
            PlanIcon =  model.PlanIcon
        };

    public static void UpdatePlan(this Plan model, UpdatePlanViewModel viewModel)
    {
        model.Title = viewModel.Title;
        model.IsFree = viewModel.PricingType == PricingType.Free ;
        model.Type = viewModel.Type;
        model.PlanIcon = viewModel.PlanIcon;
    }

    #endregion

    #region Client

    public static ClientSidePlanViewModel MapToClientPlanViewModel(this Plan model) =>
        new()
        {
            Id = model.Id,
            Title = model.Title,
            IsFree = model.IsFree,
            Type = model.Type,
            PlanIcon = model.PlanIcon,
            PlanItems = model.PlanItems.Select(i=> new ClientSidePlanItemViewModel()
            {
                AdditionalInfo = i.AdditionalInfo,
                AllocatedSpace =  i.AllocatedSpace,
                CountOfGiftUsers = i.CountOfGiftUsers,
                CountOfUsers =  i.CountOfUsers,
                Id = i.Id,
                PlanId = i.PlanId,
                PlanLength = i.PlanLength,
                Price = i.Price,
                PlanItemOptions = i.OptionsOfItem.Select(o=> new ClientSidePlanOptionViewModel
                {
                    Id = o.OptionOfSoftware.Id,
                    AdditionalInfo = o.OptionOfSoftware.AdditionalInfo,
                    Name = o.OptionOfSoftware.Name,
                    ShortDescription =  o.OptionOfSoftware.ShortDescription
                }).ToList()
                
            }).ToList()
          
        };
    
    public static ClientSideMainPagePlanViewModel MapToClientMainPagePlanViewModel(this Plan model)
    {
        return new ClientSideMainPagePlanViewModel
        {
            Id = model.Id,
            Title = model.Title,
            IsFree = model.IsFree,
            Type = model.Type,
            PlanIcon = model.PlanIcon,
            PlanItem = model.PlanItems.FirstOrDefault(i => i.PlanLength == PlanLength.OneYear)
        };
    }
    #endregion
}