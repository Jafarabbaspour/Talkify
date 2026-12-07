using Microsoft.AspNetCore.Razor.TagHelpers;

namespace TaskjooSite.Web.Helpers.TagHelpers;

public class BreadcrumbTagHelper : TagHelper
{
    private const string PageTitleAttributeName = "page-title";
    
    [HtmlAttributeName(PageTitleAttributeName)]
    public string PageTitle { get; set; }

    public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
    {
        var cc = await output.GetChildContentAsync();
        output.TagName = "section";
        output.Attributes.SetAttribute("id", "subheader");
        output.Attributes.SetAttribute("class", "bg-dark text-light relative jarallax");
        output.Content.SetHtmlContent($"<div class=\"container relative z-2\">\n<div class=\"row gy-4 gx-5 align-items-center\">\n<div class=\"col-lg-12\">\n<div class=\"spacer-double sm-hide\"></div>\n<h1 class=\"mb-3 wow fadeInUp\" data-wow-delay=\".2s\">{PageTitle}</h1>\n<div class=\"border-bottom mb-3\"></div>\n<ul class=\"crumb wow fadeInUp\">\n<li><a href=\"/\">صفحه اصلی</a></li>\n{cc.GetContent()}\n</ul>\n</div>\n</div>\n</div>\n<div class=\"gradient-edge-bottom h-50\"></div>\n<div class=\"sw-overlay\"></div>");
    }
}