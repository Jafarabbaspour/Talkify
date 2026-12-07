using TaskjooSite.Domain.Models.Blog;
using TaskjooSite.Domain.ViewModels.Common;

namespace TaskjooSite.Domain.ViewModels.Client.Blog;

public class ClientFilterBlogViewModel : BasePaging<ClientBlogViewModel>
{
    [FilterInput]
    public string? Title { get; set; }
    public byte? CategoryId { get; set; }
    public BlogCategory? Categories { get; set; }
}