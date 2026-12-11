using TalkifySite.Domain.Models.Plan;
using TalkifySite.Domain.ViewModels.License;

namespace TalkifySite.Application.Mappers.PlanMappings;

public static class OptionOfSoftwareMapper
{
    #region Admin

    public static OptionOfSoftwareViewModel MapToAdminOptionOfSoftwareViewModel(this OptionOfSoftware model) =>
        new()
        {
            Id = model.Id,
            AdditionalInfo = model.AdditionalInfo,
            Name = model.Name,
            ShortDescription = model.ShortDescription,
        };

    public static OptionOfSoftware MapToOptionOfSoftware(this CreateOptionOfSoftwareViewModel model) =>
        new()
        {
            AdditionalInfo = model.AdditionalInfo,
            Name = model.Name,
            ShortDescription = model.ShortDescription,
        };

    public static UpdateOptionOfSoftwareViewModel
        MapToAdminUpdateOptionOfSoftwareViewModel(this OptionOfSoftware model) =>
        new()
        {
            Id = model.Id,
            AdditionalInfo = model.AdditionalInfo,
            Name = model.Name,
            ShortDescription = model.ShortDescription,
        };

    public static void UpdateOptionOfSoftware(this OptionOfSoftware model, UpdateOptionOfSoftwareViewModel viewModel)
    {
        model.AdditionalInfo = viewModel.AdditionalInfo;
        model.Name = viewModel.Name;
        model.ShortDescription = viewModel.ShortDescription;
    }

    #endregion

    #region Client

    public static OptionOfSoftwareViewModel MapToClientOptionOfSoftwareViewModel(this OptionOfSoftware model) =>
        new()
        {
            Id = model.Id,
            AdditionalInfo = model.AdditionalInfo,
            Name = model.Name,
            ShortDescription = model.ShortDescription,
        };

    #endregion
}