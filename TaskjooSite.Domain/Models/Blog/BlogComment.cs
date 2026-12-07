using System.ComponentModel.DataAnnotations.Schema;
using TaskjooSite.Domain.Models.Common;

namespace TaskjooSite.Domain.Models.Blog;

public class BlogComment:BaseEntity
{
    public string FullName { get; set; }
    public string PhoneNumber { get; set; }
    public string Review { get; set; }
    public int  BlogId{ get; set; }

    #region Navigations

    [ForeignKey(nameof(BlogId))]
    public Blog Blog{ get; set; }

    #endregion
}