using System.ComponentModel.DataAnnotations.Schema;
using TaskjooSite.Domain.Models.Common;

namespace TaskjooSite.Domain.Models.Blog;

public class BlogTag:BaseEntity
{
    public string Name { get; set; }
    public int BlogId { get; set; }

    #region Navigations

    [ForeignKey(nameof(BlogId))]
    public Blog Blog { get; set; }

    #endregion
}