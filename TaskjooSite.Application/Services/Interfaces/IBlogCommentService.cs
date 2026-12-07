using TaskjooSite.Domain.ViewModels.Client.AboutUs;
using TaskjooSite.Domain.Shared;
using TaskjooSite.Domain.ViewModels.Admin.AboutUsComment;

namespace TaskjooSite.Application.Services.Interfaces;

public interface IBlogCommentService
{
    Task<AdminFilterBlogCommentViewModel> FilterAsync(AdminFilterBlogCommentViewModel filter);
    
    Task<Result> CreateAsync(AdminCreateBlogCommentViewModel model);
    
    Task<Result> UpdateAsync(AdminUpdateBlogCommentViewModel model);
    
    Task<Result<AdminUpdateBlogCommentViewModel>> FillModelForUpdateAsync(short id);
    
    Task<Result> DeleteOrRecover(short id);
    Task<Result<List<ClientBlogCommentViewModel>>> GetAllCommentsAsync();
    
}