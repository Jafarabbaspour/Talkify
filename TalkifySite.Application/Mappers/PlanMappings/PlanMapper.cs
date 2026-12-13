using TalkifySite.Domain.Enums.Plan;
using TalkifySite.Domain.Models.Plan;
using TalkifySite.Domain.ViewModels.License;

namespace TalkifySite.Application.Mappers.PlanMappings;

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
            Product = model.Product,
            IsDeleted = model.IsDeleted
        };

    public static Plan MapToPlan(this CreatePlanViewModel model) =>
        new()
        {
            Title = model.Title,
            ShortDescription = model.ShortDescription,
            IsRecommended = model.IsRecommended,
            Highlights = model.Highlights,
            IsFree = model.PricingType == PricingType.Free ,
            Type = model.Type,
            Product = model.Product,
            PlanIcon = model.PlanIcon
        };

    public static UpdatePlanViewModel MapToAdminUpdatePlanViewModel(this Plan model) =>
        new()
        {
            Id = model.Id,
            Title = model.Title,
            ShortDescription = model.ShortDescription,
            IsRecommended = model.IsRecommended,
            Highlights = model.Highlights,
            PricingType = model.IsFree ? PricingType.Free : PricingType.Paid,
            Type = model.Type,
            Product = model.Product,
            PlanIcon =  model.PlanIcon
        };

    public static void UpdatePlan(this Plan model, UpdatePlanViewModel viewModel)
    {
        model.Title = viewModel.Title;
        model.ShortDescription = viewModel.ShortDescription;
        model.IsRecommended = viewModel.IsRecommended;
        model.Highlights = viewModel.Highlights;
        model.IsFree = viewModel.PricingType == PricingType.Free ;
        model.Type = viewModel.Type;
        model.Product = viewModel.Product;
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
            Product = model.Product,
            PlanIcon = model.PlanIcon,
            ShortDescription = model.ShortDescription,
            IsRecommended = model.IsRecommended,
            Highlights = model.Highlights,
            PlanItems = model.PlanItems.Where(i => !i.IsDeleted).Select(i=> new ClientSidePlanItemViewModel()
            {
                AdditionalInfo = i.AdditionalInfo,
                AllocatedSpace =  i.AllocatedSpace,
                CountOfGiftUsers = i.CountOfGiftUsers,
                CountOfUsers =  i.CountOfUsers,
                Id = i.Id,
                PlanId = i.PlanId,
                PlanLength = i.PlanLength,
                MaxCameras = i.MaxCameras,
                Price = i.Price,
                PlanItemOptions = i.OptionsOfItem.Where(o => !o.OptionOfSoftware.IsDeleted).Select(o=> new ClientSidePlanOptionViewModel
                {
                    Id = o.OptionOfSoftware.Id,
                    AdditionalInfo = o.OptionOfSoftware.AdditionalInfo,
                    Name = o.OptionOfSoftware.Name,
                    Value = o.Value,
                    ShortDescription =  o.OptionOfSoftware.ShortDescription
                }).ToList()
                
            }).ToList()
          
        };
    #endregion
}