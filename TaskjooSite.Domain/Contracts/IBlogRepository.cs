using TaskjooSite.Domain.Contracts.Generics;
using TaskjooSite.Domain.Models.Blog;
using TaskjooSite.Domain.ViewModels.Client.Blog;

namespace TaskjooSite.Domain.Contracts;

public interface IBlogRepository: IEfRepository<Blog>
{
    Task<bool> CheckIfBlogShortLinkIsDuplicate(string shortLink);
    Task<List<LatestBlogViewModel>> GetLatestBlogs();
    Task<List<ClientBlogDetailsViewModel>> GetIndexBlogs();
    Task<List<LatestBlogViewModel>> GetBlogsByCategoryId(byte categoryId);
    Task<List<MainPageSoftwareFeatureBlogViewModel>> GetMainPageSoftwareFeaturesSectionBlogs();
}