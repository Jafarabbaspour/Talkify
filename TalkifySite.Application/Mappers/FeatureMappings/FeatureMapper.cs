using TalkifySite.Domain.Models.About;
using TalkifySite.Domain.ViewModels.License;

namespace TalkifySite.Application.Mappers.FeatureMappings;

public static class FeatureMapper
{
    #region Admin

    public static FeatureViewModel MapToAdminFeatureViewModel(this Feature model) =>
        new()
        {
            Id = model.Id,
            Title = model.Title,
            Image = model.Image,
            Description = model.Description,
        };

    public static Feature MapToFeature(this CreateFeatureViewModel model) =>
        new()
        {
            Title = model.Title,
            Description = model.Description,
        };

    public static UpdateFeatureViewModel MapToAdminUpdateFeatureViewModel(this Feature model) =>
        new()
        {
            Id = model.Id,
            Title = model.Title,
            ImageName = model.Image,
            Description = model.Description,
        };

    public static void UpdateFeature(this Feature model, UpdateFeatureViewModel viewModel)
    {
        model.Title = viewModel.Title;
        model.Description = viewModel.Description;
    }

    #endregion

    #region Client

    public static FeatureViewModel MapToClientFeatureViewModel(this Feature model) =>
        new()
        {
            Id = model.Id,
            Title = model.Title,
            Image = model.Image,
            Description = model.Description,
        };

    #endregion
}