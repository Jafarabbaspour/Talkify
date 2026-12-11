using TalkifySite.Domain.Enums.Blog;
using TalkifySite.Domain.Models.Common;

namespace TalkifySite.Domain.Models.Blog;

public sealed class BlogCategory : BaseEntity<byte>
{
    #region Properties

    public string Title { get; set; }

    public string? Image { get; set; }
    
    public string? ShortDescription { get; set; }   
    
    #endregion

    #region Relations

    public ICollection<Blog> Blogs { get; set; }

    #endregion
}