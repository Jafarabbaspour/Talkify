using TaskjooSite.Application.Services.Interfaces;
using TaskjooSite.Domain.Contracts;
using TaskjooSite.Domain.ViewModels.Client.AboutUs;
using TaskjooSite.Domain.Shared;
using TaskjooSite.Domain.ViewModels.Admin.AboutUsComment;

namespace TaskjooSite.Application.Services.Implementations;

public class BlogCommentService(IBlogCommentRepository blogCommentRepository):IBlogCommentService
{
    public async Task<AdminFilterBlogCommentViewModel> FilterAsync(AdminFilterBlogCommentViewModel filter)
    {
        throw new NotImplementedException();
    }

    public async Task<Result> CreateAsync(AdminCreateBlogCommentViewModel model)
    {
        throw new NotImplementedException();
    }

    public async Task<Result> UpdateAsync(AdminUpdateBlogCommentViewModel model)
    {
        throw new NotImplementedException();
    }

    public async Task<Result<AdminUpdateBlogCommentViewModel>> FillModelForUpdateAsync(short id)
    {
        throw new NotImplementedException();
    }

    public async Task<Result> DeleteOrRecover(short id)
    {
        throw new NotImplementedException();
    }

    public async Task<Result<List<ClientBlogCommentViewModel>>> GetAllCommentsAsync()
    {
        throw new NotImplementedException();
    }
}