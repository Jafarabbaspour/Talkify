using TalkifySite.Domain.Contracts.Generics;
using TalkifySite.Domain.Models.Blog;
using TalkifySite.Domain.ViewModels.Client.Blog;

namespace TalkifySite.Domain.Contracts;

public interface IBlogRepository: IEfRepository<Blog>
{
    Task<bool> CheckIfBlogShortLinkIsDuplicate(string shortLink);
    Task<List<LatestBlogViewModel>> GetLatestBlogs();
    Task<List<ClientBlogDetailsViewModel>> GetIndexBlogs();
    Task<List<LatestBlogViewModel>> GetBlogsByCategoryId(byte categoryId);
    Task<List<MainPageSoftwareFeatureBlogViewModel>> GetMainPageSoftwareFeaturesSectionBlogs();
}