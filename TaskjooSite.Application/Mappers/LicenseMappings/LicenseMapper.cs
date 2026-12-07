using TaskjooSite.Domain.Models.License;
using TaskjooSite.Domain.ViewModels.License;

namespace TaskjooSite.Application.Mappers.LicenseMappings;

public static class LicenseMapper
{
    #region Admin

    public static LicenseViewModel MapToAdminLicenseViewModel(this License model) =>
        new()
        { 
           Id = model.Id,
           Image = model.Image,
           Title = model.Title,
           Url = model.Url,
        };

    public static License MapToLicense(this CreateLicenseViewModel model) =>
        new()
        {
            Title = model.Title,
            Url = model.Url,
        };

    public static UpdateLicenseViewModel MapToAdminUpdateLicenseViewModel(this License model) =>
        new()
        {
            Id = model.Id,
            ImageName = model.Image,
            Title = model.Title,
            Url = model.Url,
        };

    public static void UpdateLicense(this License model, UpdateLicenseViewModel viewModel)
    {
        model.Title = viewModel.Title;
        model.Url = viewModel.Url;
    }

    #endregion

    #region Client

    public static LicenseViewModel MapToClientLicenseViewModel(this License model) =>
        new()
        {
            Id = model.Id,
            Image = model.Image,
            Title = model.Title,
            Url = model.Url,
        };

    #endregion
}