using Microsoft.AspNetCore.Mvc;

namespace TaskjooSite.Web.ViewComponents;

public class WorkProcessViewComponent : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        return View("WorkProcess");
    }
}