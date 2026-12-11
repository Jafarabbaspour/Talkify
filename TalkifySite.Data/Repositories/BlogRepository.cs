using Microsoft.EntityFrameworkCore;
using TalkifySite.Data.Context;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Models.Blog;
using TalkifySite.Data.Repositories.Generics;
using TalkifySite.Domain.Enums.Blog;
using TalkifySite.Domain.ViewModels.Client.Blog;

namespace TalkifySite.Data.Repositories;

public class BlogRepository(TalkifySiteDbContext context) : EfRepository<Blog>(context), IBlogRepository
{
    public async Task<bool> CheckIfBlogShortLinkIsDuplicate(string shortLink)
    {
        return await context.Blogs.AnyAsync(r=>r.ShortLink == shortLink);
    }

    public async Task<List<LatestBlogViewModel>> GetLatestBlogs()
    {
        return await context.Blogs.Where(r=>!r.IsDeleted && r.BlogType==BlogType.Article).OrderByDescending(r=>r.CreatedDate).Take(5).Select(b=> new LatestBlogViewModel
        {
            Id = b.Id,
            Title = b.Title,
            CreatedDate = b.CreatedDate,
            ShortDescription = b.ShortDescription,
            Slug = b.Slug,
            Image = b.Image
        }).ToListAsync();
    }

    public async Task<List<ClientBlogDetailsViewModel>> GetIndexBlogs()
    {
        return await context.Blogs.Where(r=>!r.IsDeleted && r.BlogType==BlogType.Article).OrderByDescending(r=>r.CreatedDate).Take(3).Select(b=> new ClientBlogDetailsViewModel
        {
            Id = b.Id,
            Title = b.Title,
            CreatedDate = b.CreatedDate,
            ShortDescription = b.ShortDescription,
            Slug = b.Slug,
            Image = b.Image,
            Author = b.Author,
            Description = b.Description,
            TimeToRead = b.RequiredTimeToRead
            
        }).ToListAsync();    
    }

    public async Task<List<LatestBlogViewModel>> GetBlogsByCategoryId(byte categoryId)
    {
        return await context.Blogs.Where(r=>!r.IsDeleted && r.CategoryId==categoryId)
            .OrderByDescending(r=>r.CreatedDate).Select(b=> new LatestBlogViewModel
        {
            Id = b.Id,
            Title = b.Title,
            CreatedDate = b.CreatedDate,
            ShortDescription = b.ShortDescription,
            Slug = b.Slug,
            Image = b.Image
        }).ToListAsync();
    }

    public async Task<List<MainPageSoftwareFeatureBlogViewModel>> GetMainPageSoftwareFeaturesSectionBlogs()
    {
        return await context.Blogs.Where(r=>!r.IsDeleted && r.ShowBlogInSoftwareFeaturesSectionInMainPage)
            .OrderByDescending(r=>r.CreatedDate).Take(6).Select(b=> new MainPageSoftwareFeatureBlogViewModel
        {
            Id = b.Id,
            Title = b.Title,
            CreatedDate = b.CreatedDate,
            ShortDescription = b.ShortDescription,
            Slug = b.Slug
            
        }).ToListAsync();        
    }
}