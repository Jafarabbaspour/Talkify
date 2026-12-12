using Microsoft.EntityFrameworkCore;
using TalkifySite.Application.Extensions;
using TalkifySite.Application.Generators;
using TalkifySite.Application.Mappers.BlogMappings;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Application.Statics;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Enums.Blog;
using TalkifySite.Domain.Enums.Common;
using TalkifySite.Domain.Models.Blog;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Admin.Blog;
using TalkifySite.Domain.ViewModels.Client.Blog;

namespace TalkifySite.Application.Services.Implementations;

public class BlogService(IBlogRepository blogRepository, IBlogLikeRepository blogLikeRepository,
    ISeoAdminService seoAdminService) : IBlogService
{
    #region Admin

    #region FilterAsync

    public async Task<Result<AdminFilterBlogViewModel>> FilterAsync(AdminFilterBlogViewModel filter)
    {
        filter ??= new();

        string[] includes = { nameof(Blog.Category) };

        var conditions = Filter.GenerateConditions<Blog>();
        var orders = Filter.GenerateOrders<Blog>();

        #region Filter

        if (!string.IsNullOrEmpty(filter.Title))
            conditions.Add(x => EF.Functions.Like(x.Title, $"%{filter.Title.Trim()}%"));

        if (filter.Author is not null)
            conditions.Add(x => EF.Functions.Like(x.Author, $"%{filter.Author.Trim()}%"));

        if (!filter.FromDate.IsNullOrEmptyOrWhiteSpace())
            conditions.Add(s => s.CreatedDate >= filter.FromDate!.ToMiladiDateTime());

        if (!filter.ToDate.IsNullOrEmptyOrWhiteSpace())
            conditions.Add(s => s.CreatedDate <= filter.ToDate!.ToMiladiDateTime());


        switch (filter.BlogType)
        {
            case FilterBlogType.All:
                break;
            case FilterBlogType.Article:
                conditions.Add(x => x.BlogType == BlogType.Article);
                break;
            case FilterBlogType.UserGuide:
                conditions.Add(x => x.BlogType == BlogType.UserGuide);
                break;
        }

        switch (filter.DeleteStatus)
        {
            case DeleteStatus.NotDeleted:
                conditions.Add(x => !x.IsDeleted);
                break;
            case DeleteStatus.All:
                break;
            case DeleteStatus.Deleted:
                conditions.Add(x => x.IsDeleted);
                break;
        }

        switch (filter.FilterOrderBy)
        {
            case FilterOrderBy.Descending:
                orders.Add(x => x.CreatedDate, FilterOrderBy.Descending);
                break;

            case FilterOrderBy.Ascending:
                orders.Add(x => x.CreatedDate);
                break;
        }

        #endregion

        await blogRepository.FilterAsync(filter, conditions, x => x.MapToAdminBlogViewModel(), orders,
            includes: includes);

        var votes = await blogLikeRepository.CountVotesAsync(filter.Entities.Select(x => x.Id).ToList());
        foreach (var blog in filter.Entities)
            (blog.UsefulYes, blog.UsefulNo) = votes.GetValueOrDefault(blog.Id);

        return filter;
    }

    #endregion

    #region CreateAsync

    public async Task<Result> CreateAsync(AdminCreateBlogViewModel model)
    {
        #region Validations

        model.Slug = model.Slug.ToSlug();
        if (await blogRepository.AnyAsync(x => x.Slug == model.Slug))
            return Result.Failure(string.Format(ErrorMessages.AlreadyExistError, "آدرس صفحه"));

        #endregion

        string shortLink;
        do
        {
            shortLink = ShortLinkGenerators.GenerateShortLink();
        } while (await blogRepository.CheckIfBlogShortLinkIsDuplicate(shortLink));

        model.ShortLink = shortLink;

        var blog = model.MapToBlog();


        #region Add Image

        if (model.Image is not null)
        {
            var guidFileName = Guid.NewGuid().ToString();
            var result = await model.Image.AddImageToServer(FilePaths.BlogOriginalImage, 384, 269,
                FilePaths.BlogThumbImage, suggestedFileName: guidFileName);
            if (result.IsFailure)
                return Result.Failure(result.Message);
            blog.Image = result.Value;
        }

        #endregion

        await blogRepository.InsertAsync(blog);
        await blogRepository.SaveChangesAsync();

        return Result.Success(SuccessMessages.SuccessfullyDone);
    }

    #endregion

    #region FillModelForUpdateAsync

    public async Task<Result<AdminUpdateBlogViewModel>> FillModelForUpdateAsync(int id)
    {
        if (id < 1)
            return Result.Failure<AdminUpdateBlogViewModel>(ErrorMessages.BadRequestError);


        var blog = await blogRepository.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

        if (blog is null)
            return Result.Failure<AdminUpdateBlogViewModel>(ErrorMessages.NotFoundError);

        return blog.MapToAdminUpdateBlogViewModel();
    }

    #endregion

    #region UpdateAsync

    public async Task<Result> UpdateAsync(AdminUpdateBlogViewModel model)
    {
        #region Validations

        if (model.Id < 1)
            return Result.Failure(ErrorMessages.BadRequestError);


        model.Slug = model.Slug.ToSlug();

        if (await blogRepository.AnyAsync(x => x.Slug == model.Slug && x.Id != model.Id))
            return Result.Failure(string.Format(ErrorMessages.AlreadyExistError, "آدرس صفحه"));

        #endregion


        var blog = await blogRepository.FirstOrDefaultAsync(x => x.Id == model.Id && !x.IsDeleted);

        if (blog is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        var oldPath = PublicPath(blog);
        blog.UpdateBlog(model);

        if (model.Image is not null)
        {
            var result = await model.Image.AddImageToServer(FilePaths.BlogOriginalImage, 384, 269,
                FilePaths.BlogThumbImage, deleteFileName: blog.Image);
            if (result.IsFailure)
                return Result.Failure(result.Message);
            blog.Image = result.Value;
        }

        blogRepository.Update(blog);
        await blogRepository.SaveChangesAsync();

        // a renamed article or guide keeps its old address working
        await seoAdminService.RegisterUrlChangeAsync(oldPath, PublicPath(blog));

        return Result.Success(SuccessMessages.UpdateSuccessfullyDone);
    }

    #endregion

    private static string PublicPath(TalkifySite.Domain.Models.Blog.Blog blog) =>
        TalkifySite.Application.Seo.SeoPageDataFactory.ContentPath(
            blog.BlogType == TalkifySite.Domain.Enums.Blog.BlogType.UserGuide
                ? TalkifySite.Domain.ViewModels.Seo.SeoContentType.Guide
                : TalkifySite.Domain.ViewModels.Seo.SeoContentType.Blog, blog.Slug);

    #region DeleteOrRecoverAsync

    public async Task<Result> DeleteOrRecoverAsync(int id)
    {
        if (id < 1)
            return Result.Failure(ErrorMessages.SomethingWentWrong);

        var blog = await blogRepository.GetByIdAsync(id);

        if (blog is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        var result = blogRepository.SoftDeleteOrRecover(blog);
        await blogRepository.SaveChangesAsync();

        return result ? Result.Success(SuccessMessages.DeleteSuccess) : Result.Success(SuccessMessages.RecoverSuccess);
    }

    #endregion

    #region ShowRemoveBlogInSoftwareFeaturesSectionInMainPage

    public async Task<Result> ShowRemoveBlogInSoftwareFeaturesSectionInMainPage(int id)
    {
        if (id < 1)
            return Result.Failure(ErrorMessages.SomethingWentWrong);

        var blog = await blogRepository.GetByIdAsync(id);

        if (blog is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        blog.ShowBlogInSoftwareFeaturesSectionInMainPage = !blog.ShowBlogInSoftwareFeaturesSectionInMainPage;
        blogRepository.Update(blog);
        await blogRepository.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<Result> ShowRemoveBlogInHelpDeskSectionInMainPage(int id)
    {
        if (id < 1)
            return Result.Failure(ErrorMessages.SomethingWentWrong);

        var blog = await blogRepository.GetByIdAsync(id);

        if (blog is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        blog.ShowBlogInHelpDeskSectionInMainPage = !blog.ShowBlogInHelpDeskSectionInMainPage;
        blogRepository.Update(blog);
        await blogRepository.SaveChangesAsync();

        return Result.Success();
        
    }

    #endregion

    #endregion

    #region Client

    #region FilterAsync

    public async Task<Result<ClientFilterBlogViewModel>> FilterAsync(ClientFilterBlogViewModel filter)
    {
        filter ??= new();

        var conditions = Filter.GenerateConditions<Blog>();
        var orders = Filter.GenerateOrders<Blog>();

        conditions.Add(x => !x.IsDeleted);
        conditions.Add(x => x.BlogType == BlogType.Article);

        orders.Add(x => x.CreatedDate, FilterOrderBy.Descending);

        if (!string.IsNullOrEmpty(filter.Title))
            conditions.Add(x => EF.Functions.Like(x.Title, $"%{filter.Title.Trim()}%"));

        if (filter.CategoryId is not null)
            conditions.Add(x => x.CategoryId == filter.CategoryId);

        await blogRepository.FilterAsync(filter, conditions, x => x.MapToClientBlogViewModel(), orders);
        return filter;
    }

    public async Task<ClientFilterBlogViewModel> FilterHelpDeskAsync(ClientFilterBlogViewModel filter)
    {
        var conditions = Filter.GenerateConditions<Blog>();

        conditions.Add(x => !x.IsDeleted);

        conditions.Add(x => x.BlogType == BlogType.UserGuide);

        if (!string.IsNullOrEmpty(filter.Title))
            conditions.Add(x => EF.Functions.Like(x.Title, $"%{filter.Title.Trim()}%"));

        string[] includes = { nameof(Blog.Category) };

        await blogRepository.FilterAsync(filter, conditions,
            x => x.MapToClientHelpDeskViewModel(),
            cancellationToken: CancellationToken.None, includes: includes);

        return filter;
    }

    public async Task<List<ClientBlogViewModel>> GetMainPageHelpDesk()
    {
        string[] includes = { nameof(Blog.Category) };

        var result = await blogRepository.GetAllAsync(
            x => !x.IsDeleted && x.BlogType == BlogType.UserGuide && x.ShowBlogInHelpDeskSectionInMainPage,
            cancellationToken: CancellationToken.None, includes: includes);

        return result.Select(b => b.MapToClientHelpDeskViewModel()).ToList();   
    }

    #endregion

    #region GetBySlugAsync

    public async Task<Result<ClientBlogDetailsViewModel>> GetBySlugAsync(string slug)
    {
        if (string.IsNullOrEmpty(slug))
            return Result.Failure<ClientBlogDetailsViewModel>(ErrorMessages.BadRequestError);

        var blog = await blogRepository.FirstOrDefaultAsync(x => x.Slug == slug && !x.IsDeleted);

        if (blog is null)
            return Result.Failure<ClientBlogDetailsViewModel>(ErrorMessages.NotFoundError);

        return blog.MapToClientBlogDetailsViewModel();
    }

    #endregion

    #region GetSlugByIdAsync

    public async Task<Result<string>> GetSlugByIdAsync(int id)
    {
        if (id < 1)
            return Result.Failure<string>(ErrorMessages.BadRequestError);

        var result = await blogRepository.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

        if (result is null)
            return Result.Failure<string>(ErrorMessages.NotFoundError);

        return result.Slug;
    }

    public async Task<List<LatestBlogViewModel>> LatestBlogs()
    {
        return await blogRepository.GetLatestBlogs();
    }

    public async Task<List<LatestBlogViewModel>> GetBlogsByCategoryId(byte categoryId)
    {
        return await blogRepository.GetBlogsByCategoryId(categoryId);
    }

    public async Task<List<ClientBlogDetailsViewModel>> IndexBlogs()
    {
        return await blogRepository.GetIndexBlogs();
    }

    public async Task<MainPageSoftwareFeaturesBlogViewModel> GetMainPageSoftwareFeaturesSectionBlogs()
    {
        var blogs = await blogRepository.GetMainPageSoftwareFeaturesSectionBlogs();

        return new MainPageSoftwareFeaturesBlogViewModel
        {
            FirstBlog = blogs.ElementAtOrDefault(0),
            SecondBlog = blogs.ElementAtOrDefault(1),
            ThirdBlog = blogs.ElementAtOrDefault(2),
            FourthBlog = blogs.ElementAtOrDefault(3),
            FifthBlog = blogs.ElementAtOrDefault(4),
            SixthBlog = blogs.ElementAtOrDefault(5)
        };
    }

    #endregion

    #endregion

    #region Was this guide useful?

    public async Task<GuideVoteViewModel> GetGuideVoteAsync(int blogId, int? userId, string ipAddress) =>
        new((await FindVoteAsync(blogId, userId, ipAddress))?.IsUseful,
            await blogLikeRepository.CountAsync(x => x.BlogId == blogId && x.IsUseful));

    public async Task<Result> VoteGuideAsync(string slug, int? userId, string ipAddress, bool isUseful)
    {
        var guide = await blogRepository.FirstOrDefaultAsync(x =>
            x.Slug == slug && !x.IsDeleted && x.BlogType == Domain.Enums.Blog.BlogType.UserGuide);
        if (guide is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        var vote = await FindVoteAsync(guide.Id, userId, ipAddress);
        if (vote is null)
            await blogLikeRepository.InsertAsync(new BlogLike
            {
                BlogId = guide.Id, UserId = userId, IpAddress = ipAddress, IsUseful = isUseful, CreatedDate = DateTime.Now
            });
        else
            vote.IsUseful = isUseful; // a person may change their mind

        try
        {
            await blogLikeRepository.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // a second click arrived at the same moment: the unique index kept one vote
        }

        return Result.Success();
    }

    private Task<BlogLike?> FindVoteAsync(int blogId, int? userId, string ipAddress) =>
        userId is { } id
            ? blogLikeRepository.FirstOrDefaultAsync(x => x.BlogId == blogId && x.UserId == id)
            : blogLikeRepository.FirstOrDefaultAsync(x => x.BlogId == blogId && x.UserId == null && x.IpAddress == ipAddress);

    #endregion
}