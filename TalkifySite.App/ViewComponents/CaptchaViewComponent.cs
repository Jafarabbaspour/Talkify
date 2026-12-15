using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Enums.Captcha;
using Microsoft.AspNetCore.Mvc;

namespace TalkifySite.App.ViewComponents;

public class CaptchaViewComponent(ICaptchaService captchaService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync(CaptchaSection section)
    {
        var model = await captchaService.GetCaptchaBySectionAsync(section);

        return model is null ? Content(string.Empty) : View("Captcha", model);
    }
}
