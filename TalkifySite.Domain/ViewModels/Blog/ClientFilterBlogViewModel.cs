using TalkifySite.Domain.Models.Blog;
using TalkifySite.Domain.ViewModels.Common;

namespace TalkifySite.Domain.ViewModels.Client.Blog;

public class ClientFilterBlogViewModel : BasePaging<ClientBlogViewModel>
{
    [FilterInput]
    public string? Title { get; set; }
    public byte? CategoryId { get; set; }
    public BlogCategory? Categories { get; set; }
}