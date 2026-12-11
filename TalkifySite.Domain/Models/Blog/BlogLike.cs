using System.ComponentModel.DataAnnotations.Schema;
using TalkifySite.Domain.Models.Common;

namespace TalkifySite.Domain.Models.Blog;

public class BlogLike:BaseEntity
{
    public int UsefulCount { get; set; }
    public int TrashCount { get; set; }
    public int BlogId { get; set; }
    public int UserId { get; set; }

    #region Navigations

    [ForeignKey(nameof(BlogId))]
    public Blog Blog { get; set; }
    
    [ForeignKey(nameof(UserId))]
    public User.User User { get; set; }

    #endregion
}