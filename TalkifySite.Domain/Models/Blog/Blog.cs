using TalkifySite.Domain.Enums.Blog;
using TalkifySite.Domain.Models.Common;

namespace TalkifySite.Domain.Models.Blog;

public sealed class Blog : BaseEntity
{
    #region Properties

    public string Title { get; set; }
    public string Slug { get; set; }
    public string ShortLink { get; set; }
    public string ShortDescription { get; set; }
    public string Description { get; set; }
    public string? Image { get; set; }
    public string? Video { get; set; }
    public int RequiredTimeToRead { get; set; }
    public BlogType BlogType { get; set; }
    public string? Author { get; set; }
    public byte? CategoryId { get; set; }
    public bool ShowBlogInSoftwareFeaturesSectionInMainPage { get; set; }
    public bool ShowBlogInHelpDeskSectionInMainPage { get; set; }
    
    #endregion

    #region Relations

    public BlogCategory Category { get; set; }
    public ICollection<BlogComment> BlogComments { get; set; }
    public ICollection<BlogTag> BlogTags { get; set; }
    public ICollection<BlogLike> BlogLikes { get; set; }

    #endregion
}