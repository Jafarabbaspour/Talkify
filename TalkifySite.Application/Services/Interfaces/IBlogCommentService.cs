using TalkifySite.Domain.ViewModels.Client.AboutUs;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Admin.AboutUsComment;

namespace TalkifySite.Application.Services.Interfaces;

public interface IBlogCommentService
{
    Task<AdminFilterBlogCommentViewModel> FilterAsync(AdminFilterBlogCommentViewModel filter);
    
    Task<Result> CreateAsync(AdminCreateBlogCommentViewModel model);
    
    Task<Result> UpdateAsync(AdminUpdateBlogCommentViewModel model);
    
    Task<Result<AdminUpdateBlogCommentViewModel>> FillModelForUpdateAsync(short id);
    
    Task<Result> DeleteOrRecover(short id);
    Task<Result<List<ClientBlogCommentViewModel>>> GetAllCommentsAsync();
    
}