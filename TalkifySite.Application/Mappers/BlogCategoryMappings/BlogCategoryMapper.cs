using TalkifySite.Domain.Models.About;
using TalkifySite.Domain.Models.Blog;
using TalkifySite.Domain.ViewModels.Blog;
using TalkifySite.Domain.ViewModels.License;

namespace TalkifySite.Application.Mappers.BlogCategoryMappings;

public static class BlogCategoryMapper
{
    #region Admin

    public static AdminSideBlogCategoryViewModel MapToAdminBlogCategoryViewModel(this BlogCategory model) =>
        new()
        {
            Id = model.Id,
            Title = model.Title,
            Image = model.Image,
            ShortDescription = model.ShortDescription
        };

    public static BlogCategory MapToBlogCategory(this AdminSideCreateBlogCategoryViewModel model) =>
        new()
        {
            Title = model.Title,
            ShortDescription = model.ShortDescription,
        };

    public static AdminSideUpdateBlogCategoryViewModel MapToAdminUpdateBlogCategoryViewModel(this BlogCategory model) =>
        new()
        {
            Id = model.Id,
            Title = model.Title,
            Image = model.Image,
            ShortDescription = model.ShortDescription,
          
        };

    public static void UpdateBlogCategory(this BlogCategory model, AdminSideUpdateBlogCategoryViewModel viewModel)
    {
        model.Title = viewModel.Title;
        model.Image = viewModel.Image;
        model.ShortDescription = viewModel.ShortDescription;
    }

    #endregion

    #region Client

    public static AdminSideBlogCategoryViewModel MapToClientBlogCategoryViewModel(this BlogCategory model) =>
        new()
        {
            Id = model.Id,
            Title = model.Title,
            Image = model.Image,
            ShortDescription = model.ShortDescription,
          
        };

    #endregion
}