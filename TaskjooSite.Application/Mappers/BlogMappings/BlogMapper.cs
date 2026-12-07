using TaskjooSite.Application.Generators;
using TaskjooSite.Domain.Models.Blog;
using TaskjooSite.Domain.ViewModels.Admin.Blog;
using TaskjooSite.Domain.ViewModels.Client.Blog;

namespace TaskjooSite.Application.Mappers.BlogMappings;

public static class BlogMapper
{
    #region Admin

    public static AdminBlogViewModel MapToAdminBlogViewModel(this Blog model) =>
        new()
        {
            Id = model.Id,
            Author = model.Author,
            Title = model.Title,
            CreatedDate = model.CreatedDate,
            IsDeleted = model.IsDeleted,
            RequiredTimeToRead = model.RequiredTimeToRead,
            BlogType = model.BlogType,
            Image = model.Image,
            ShowBlogInSoftwareFeaturesSectionInMainPage = model.ShowBlogInSoftwareFeaturesSectionInMainPage,
            CategoryName = model.Category.Title,
            ShowBlogInHelpDeskSectionInMainPage = model.ShowBlogInHelpDeskSectionInMainPage
        };

    public static Blog MapToBlog(this AdminCreateBlogViewModel model) =>
        new()
        {
            Title = model.Title,
            Description = model.Description,
            ShortDescription = model.ShortDescription,
            Slug = model.Slug.Trim().ToLower(),
            Author = model.Author,
            RequiredTimeToRead = model.RequiredTimeToRead,
            BlogType = model.BlogType,
            Video = model.VideoName,
            ShortLink = model.ShortLink,
            CategoryId = model.CategoryId
        };

    public static AdminUpdateBlogViewModel MapToAdminUpdateBlogViewModel(this Blog model) =>
        new()
        {
            Id = model.Id,
            Title = model.Title,
            Description = model.Description,
            ShortDescription = model.ShortDescription,
            Slug = model.Slug.Trim().ToLower(),
            Author = model.Author,
            ImageUrl = model.Image,
            RequiredTimeToRead = model.RequiredTimeToRead,
            VideoName = model.Video,
            BlogType = model.BlogType,
            CategoryId = model.CategoryId,
        };

    public static void UpdateBlog(this Blog blog, AdminUpdateBlogViewModel model)
    {
        blog.Title = model.Title;
        blog.Description = model.Description;
        blog.ShortDescription = model.ShortDescription;
        blog.Slug = model.Slug.Trim().ToLower();
        blog.Author = model.Author;
        blog.Image = model.ImageUrl;
        blog.Video = model.VideoName;
        blog.BlogType = model.BlogType;
        blog.RequiredTimeToRead = model.RequiredTimeToRead;
        blog.CategoryId = model.CategoryId;
    }

    #endregion

    #region Client

    public static ClientBlogDetailsViewModel MapToClientBlogDetailsViewModel(this Blog model) =>
        new()
        {
            Id = model.Id,
            Title = model.Title,
            Description = model.Description,
            ShortDescription = model.ShortDescription,
            Image = model.Image,
            Author = model.Author,
            CreatedDate = model.CreatedDate,
            Video = model.Video,
            BlogType = model.BlogType,
            Slug = model.Slug.Trim().ToLower(),
            TimeToRead = model.RequiredTimeToRead / 60,
            CategoryId = model.CategoryId,
            ShowBlogInSoftwareFeaturesSectionInMainPage = model.ShowBlogInSoftwareFeaturesSectionInMainPage,
            ShowBlogInHelpDeskSectionInMainPage = model.ShowBlogInHelpDeskSectionInMainPage
            
        };

    public static ClientBlogViewModel MapToClientBlogViewModel(this Blog model) =>
        new()
        {
            Id = model.Id,
            Title = model.Title,
            Author = model.Author,
            CreatedDate = model.CreatedDate,
            Image = model.Image,
            Video = model.Video,
            ShortDescription = model.ShortDescription,
            Slug = model.Slug.Trim().ToLower(),
            TimeToRead = model.RequiredTimeToRead / 60,
            BlogType = model.BlogType,
            CategoryId = model.CategoryId,
            ShowBlogInSoftwareFeaturesSectionInMainPage = model.ShowBlogInSoftwareFeaturesSectionInMainPage,
            ShowBlogInHelpDeskSectionInMainPage = model.ShowBlogInHelpDeskSectionInMainPage

        };
    public static ClientBlogViewModel MapToClientHelpDeskViewModel(this Blog model) =>
        new()
        {
            Id = model.Id,
            Title = model.Title,
            Author = model.Author,
            CreatedDate = model.CreatedDate,
            Image = model.Image,
            Video = model.Video,
            ShortDescription = model.ShortDescription,
            Slug = model.Slug.Trim().ToLower(),
            TimeToRead = model.RequiredTimeToRead / 60,
            BlogType = model.BlogType,
            CategoryId = model.CategoryId,
            Category = model.Category,
            ShowBlogInSoftwareFeaturesSectionInMainPage = model.ShowBlogInSoftwareFeaturesSectionInMainPage,
            ShowBlogInHelpDeskSectionInMainPage = model.ShowBlogInHelpDeskSectionInMainPage

        };

    #endregion
}