
using TaskjooSite.Domain.Models.About;
using TaskjooSite.Domain.ViewModels.Admin.AboutUs;

namespace TaskjooSite.Application.Mappers.AboutMappings;

public static class AboutMapper
{
    public static AdminUpdateAboutViewModel MapToAdminAboutUsUpdateAsync(this About model) =>
        new()
        {
           Text = model.Text,
           Title = model.Title,
           ImageName = model.Image,
           TextForFooter = model.TextForFooter,
           VideoName = model.Video,
           
        };

    public static void MapToAboutUs(this About model, AdminUpdateAboutViewModel viewModel)
    {
        model.Text = viewModel.Text;
        model.Title = viewModel.Title;
        model.Image = viewModel.ImageName;
        model.Video = viewModel.VideoName;
        model.TextForFooter = viewModel.TextForFooter;
    }

    public static ClientAboutViewModel MapToClientAboutUsViewModel(this About model) =>
        new()
        {
            Text = model.Text,
            Title = model.Title,
        };
    
    public static ClientAboutViewModel MapToClientFooterAboutUsViewModel(this About model) =>
        new()
        {
            Title = model.Title,
            TextForFooter = model.TextForFooter,
        };
}