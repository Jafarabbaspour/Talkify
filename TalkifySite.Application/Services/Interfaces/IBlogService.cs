using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Admin.Blog;
using TalkifySite.Domain.ViewModels.Client.Blog;

namespace TalkifySite.Application.Services.Interfaces;

public interface IBlogService
{
   #region Blog

   Task<Result<AdminFilterBlogViewModel>> FilterAsync(AdminFilterBlogViewModel filter);

   Task<Result> CreateAsync(AdminCreateBlogViewModel model);

   Task<Result> UpdateAsync(AdminUpdateBlogViewModel model);

   Task<Result<AdminUpdateBlogViewModel>> FillModelForUpdateAsync(int id);

   Task<Result> DeleteOrRecoverAsync(int id);
   Task<Result> ShowRemoveBlogInSoftwareFeaturesSectionInMainPage(int id);
   Task<Result> ShowRemoveBlogInHelpDeskSectionInMainPage(int id);

   Task<Result<ClientFilterBlogViewModel>> FilterAsync(ClientFilterBlogViewModel filter);
   Task<ClientFilterBlogViewModel> FilterHelpDeskAsync(ClientFilterBlogViewModel filter);

   Task<Result<ClientBlogDetailsViewModel>> GetBySlugAsync(string slug);

   Task<Result<string>> GetSlugByIdAsync(int id);
   
   Task<List<LatestBlogViewModel>> LatestBlogs();
   Task<List<LatestBlogViewModel>> GetBlogsByCategoryId(byte categoryId);
   
   Task<List<ClientBlogDetailsViewModel>> IndexBlogs();
   Task<MainPageSoftwareFeaturesBlogViewModel> GetMainPageSoftwareFeaturesSectionBlogs();
   Task<List<ClientBlogViewModel>> GetMainPageHelpDesk();

   #endregion

   #region Blog like

   Task<GuideVoteViewModel> GetGuideVoteAsync(int blogId, int? userId, string ipAddress);
   Task<Result> VoteGuideAsync(string slug, int? userId, string ipAddress, bool isUseful);

   #endregion

}