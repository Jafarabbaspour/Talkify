namespace TalkifySite.Domain.ViewModels.Seo;

public enum SeoContentType
{
    Blog = 1,
    Guide = 2
}

public sealed class SeoContentItem
{
    public SeoContentType Type { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Summary { get; set; }
    public string? Image { get; set; }
    public string? Category { get; set; }
}
