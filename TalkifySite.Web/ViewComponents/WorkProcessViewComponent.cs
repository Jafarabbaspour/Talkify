using Microsoft.AspNetCore.Mvc;

namespace TalkifySite.Web.ViewComponents;

public class WorkProcessViewComponent : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        return View("WorkProcess");
    }
}