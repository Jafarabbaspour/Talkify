using System.ComponentModel.DataAnnotations.Schema;
using TalkifySite.Domain.Models.Common;

namespace TalkifySite.Domain.Models.Blog;

/// <summary>One answer to "was this guide useful?": one per user, or per address for a visitor.</summary>
public class BlogLike : BaseEntity
{
    public bool IsUseful { get; set; }
    public int BlogId { get; set; }
    public int? UserId { get; set; }
    public string? IpAddress { get; set; }

    #region Navigations

    [ForeignKey(nameof(BlogId))]
    public Blog Blog { get; set; }

    [ForeignKey(nameof(UserId))]
    public User.User? User { get; set; }

    #endregion
}
