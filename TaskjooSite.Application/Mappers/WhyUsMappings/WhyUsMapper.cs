using TaskjooSite.Domain.Models.About;
using TaskjooSite.Domain.ViewModels.License;

namespace TaskjooSite.Application.Mappers.WhyUsMappings;

public static class WhyUsMapper
{
    #region Admin

    public static WhyUsViewModel MapToAdminWhyUsViewModel(this WhyUs model) =>
        new()
        {
            Id = model.Id,
            Title = model.Title,
            Image = model.Image,
            Description = model.Description,
        };

    public static WhyUs MapToWhyUs(this CreateWhyUsViewModel model) =>
        new()
        {
            Title = model.Title,
            Description = model.Description,
        };

    public static UpdateWhyUsViewModel MapToAdminUpdateWhyUsViewModel(this WhyUs model) =>
        new()
        {
            Id = model.Id,
            Title = model.Title,
            ImageName = model.Image,
            Description = model.Description,
        };

    public static void UpdateWhyUs(this WhyUs model, UpdateWhyUsViewModel viewModel)
    {
        model.Title = viewModel.Title;
        model.Description = viewModel.Description;
    }

    #endregion

    #region Client

    public static WhyUsViewModel MapToClientWhyUsViewModel(this WhyUs model) =>
        new()
        {
            Id = model.Id,
            Title = model.Title,
            Image = model.Image,
            Description = model.Description,
        };

    #endregion
}