using TaskjooSite.Application.Extensions;
using TaskjooSite.Application.Mappers.BlogCategoryMappings;
using TaskjooSite.Application.Services.Interfaces;
using TaskjooSite.Application.Statics;
using TaskjooSite.Domain.Contracts;
using TaskjooSite.Domain.Enums.Blog;
using TaskjooSite.Domain.Enums.Common;
using TaskjooSite.Domain.Models.Blog;
using TaskjooSite.Domain.Shared;
using TaskjooSite.Domain.ViewModels.Blog;

namespace TaskjooSite.Application.Services.Implementations;

public class BlogCategoryService(IBlogCategoryRepository blogCategoryRepository) : IBlogCategoryService
{
    public async Task<Result<AdminFilterBlogCategoryViewModel>> FilterAsync(AdminFilterBlogCategoryViewModel filter)
    {
        filter ??= new();

        var conditions = Filter.GenerateConditions<BlogCategory>();
        var orders = Filter.GenerateOrders<BlogCategory>();

        #region Filter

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

       

        #endregion

        await blogCategoryRepository.FilterAsync(filter, conditions, x => x.MapToAdminBlogCategoryViewModel(), orders);
        return filter;
    }

    public async Task<Result> CreateAsync(AdminSideCreateBlogCategoryViewModel model)
    {
        var blogCategory = model.MapToBlogCategory();
        
        if (model.Image is not null)
        {
            var result = await model.Image.AddImageToServer(FilePaths.BlogCategoryImage,  384, 269, FilePaths.BlogCategoryThumbImage, deleteFileName: blogCategory.Image);
            if (result.IsFailure)
                return Result.Failure(result.Message);
            blogCategory.Image = result.Value;
        }
        
        await blogCategoryRepository.InsertAsync(blogCategory);
        await blogCategoryRepository.SaveChangesAsync();

        return Result.Success(SuccessMessages.InsertSuccessfullyDone);
    }

    public async Task<Result<AdminSideUpdateBlogCategoryViewModel>> FillModelForUpdateAsync(short id)
    {
        if (id < 1)
            return Result.Failure<AdminSideUpdateBlogCategoryViewModel>(ErrorMessages.BadRequestError);

        var blogCategory = await blogCategoryRepository.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

        if (blogCategory is null)
            return Result.Failure<AdminSideUpdateBlogCategoryViewModel>(ErrorMessages.NotFoundError);

        return blogCategory.MapToAdminUpdateBlogCategoryViewModel();
    }

    public async Task<Result> UpdateAsync(AdminSideUpdateBlogCategoryViewModel model)
    {
        if (model.Id < 1)
            return Result.Failure(ErrorMessages.BadRequestError);

        var blogCategory = await blogCategoryRepository.FirstOrDefaultAsync(x => x.Id == model.Id && !x.IsDeleted);

        if (blogCategory is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        blogCategory.UpdateBlogCategory(model);
        
        if (model.ImageFile is not null)
        {
            var result = await model.ImageFile.AddImageToServer(FilePaths.BlogCategoryImage,  384, 269, FilePaths.BlogCategoryThumbImage, deleteFileName: blogCategory.Image);
            if (result.IsFailure)
                return Result.Failure(result.Message);
            blogCategory.Image = result.Value;
        }
        
        blogCategoryRepository.Update(blogCategory);
        await blogCategoryRepository.SaveChangesAsync();

        return Result.Success(SuccessMessages.UpdateSuccessfullyDone);
    }

    public async Task<Result> DeleteOrRecoverAsync(byte id)
    {
        if (id < 1)
            return Result.Failure(ErrorMessages.SomethingWentWrong);

        var blogCategory = await blogCategoryRepository.GetByIdAsync(id);

        if (blogCategory is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        var result = blogCategoryRepository.SoftDeleteOrRecover(blogCategory);
        await blogCategoryRepository.SaveChangesAsync();

        return result ? Result.Success(SuccessMessages.DeleteSuccess) : Result.Success(SuccessMessages.RecoverSuccess);
    }

    public async Task<List<AdminSideBlogCategoryViewModel>> GetAllAsync()
    {
        var categories = await blogCategoryRepository.GetAllAsync(c=>!c.IsDeleted );
        return categories.Select(c => new AdminSideBlogCategoryViewModel
        {
            Id = c.Id,
            Title = c.Title,
        }).ToList();
    }

    public async Task<List<BlogCategoryViewModel>> GetAllBlogCategoriesAsync()
    {
        var categories = await blogCategoryRepository
            .GetAllAsync(c=>!c.IsDeleted && c.Blogs.Any(b=>b.BlogType==BlogType.Article));
        
        return categories.Select(c => new BlogCategoryViewModel
        {
            Id = c.Id,
            Title = c.Title,
        }).ToList();
        
    }

    public async Task<List<HelpDeskCategoryViewModel>> GetAllHelpDeskCategories()
    {
        var categories = await blogCategoryRepository
            .GetAllAsync(c=>!c.IsDeleted && c.Blogs.Any(b=>b.BlogType==BlogType.UserGuide));
        
        return categories.Select(c => new HelpDeskCategoryViewModel
        {
            Id = c.Id,
            Title = c.Title,
        }).ToList();    
    }
}