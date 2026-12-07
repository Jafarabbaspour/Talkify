using TaskjooSite.Domain.Shared;
using TaskjooSite.Domain.ViewModels.Blog;

namespace TaskjooSite.Application.Services.Interfaces;

public interface IBlogCategoryService
{

    Task<Result<AdminFilterBlogCategoryViewModel>> FilterAsync(AdminFilterBlogCategoryViewModel filter);

    Task<Result> CreateAsync(AdminSideCreateBlogCategoryViewModel model);

    Task<Result<AdminSideUpdateBlogCategoryViewModel>> FillModelForUpdateAsync(short id);

    Task<Result> UpdateAsync(AdminSideUpdateBlogCategoryViewModel model);
    
    Task<Result> DeleteOrRecoverAsync(byte id);

    Task<List<AdminSideBlogCategoryViewModel>> GetAllAsync();
    Task<List<BlogCategoryViewModel>> GetAllBlogCategoriesAsync();
    Task<List<HelpDeskCategoryViewModel>> GetAllHelpDeskCategories();

}