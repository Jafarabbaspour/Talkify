using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Data.Statics;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Seo;
using TalkifySite.Web.ActionFilters;
using TalkifySite.Web.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace TalkifySite.Web.Areas.Admin.Controllers;

/// <summary>
/// The SEO control center. RequireAdmin is always enforced: these settings write into the head of every page
/// and can redirect any public address.
/// </summary>
[RequireAdmin]
[InvokePermission(PermissionName.SeoManagement)]
public class SeoController(ISeoAdminService seoService) : AdminBaseController
{
    #region Settings sections

    [HttpGet]
    public async Task<IActionResult> Global(CancellationToken cancellationToken) =>
        View(await seoService.GetSectionAsync<SeoGlobalViewModel>(cancellationToken));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Global(SeoGlobalViewModel model, CancellationToken cancellationToken) =>
        SaveSectionAsync(model, () => seoService.SaveGlobalAsync(model, cancellationToken), nameof(Global));

    [HttpGet]
    public async Task<IActionResult> Templates(CancellationToken cancellationToken) =>
        View(await seoService.GetSectionAsync<SeoTemplatesViewModel>(cancellationToken));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Templates(SeoTemplatesViewModel model, CancellationToken cancellationToken) =>
        SaveSectionAsync(model, () => seoService.SaveTemplatesAsync(model, cancellationToken), nameof(Templates));

    [HttpGet]
    public async Task<IActionResult> Technical(CancellationToken cancellationToken) =>
        View(await seoService.GetSectionAsync<SeoTechnicalViewModel>(cancellationToken));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Technical(SeoTechnicalViewModel model, CancellationToken cancellationToken) =>
        SaveSectionAsync(model, () => seoService.SaveTechnicalAsync(model, cancellationToken), nameof(Technical));

    [HttpGet]
    public async Task<IActionResult> Sitemap(CancellationToken cancellationToken) =>
        View(await seoService.GetSectionAsync<SeoSitemapViewModel>(cancellationToken));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Sitemap(SeoSitemapViewModel model, CancellationToken cancellationToken) =>
        SaveSectionAsync(model, () => seoService.SaveSitemapAsync(model, cancellationToken), nameof(Sitemap));

    /// <summary>A failed save shows the form again with what the admin typed.</summary>
    private async Task<IActionResult> SaveSectionAsync(object model, Func<Task<Result>> save, string action)
    {
        if (!ModelState.IsValid)
        {
            ShowToasterErrorMessage(ModelState.GetModelErrorsAsString());
            return View(action, model);
        }

        var result = await save();
        if (result.IsFailure)
        {
            ShowToasterErrorMessage(result.Message!);
            return View(action, model);
        }

        ShowToasterSuccessMessage(result.Message!);
        return RedirectToAction(action);
    }

    #endregion

    #region Pages

    [HttpGet]
    public async Task<IActionResult> Pages(string? search, string? filter, CancellationToken cancellationToken) =>
        View(await seoService.GetPagesAsync(search, filter, cancellationToken));

    [HttpGet]
    public async Task<IActionResult> EditPage(int id, string? path, CancellationToken cancellationToken)
    {
        var result = await seoService.GetPageAsync(id, path, cancellationToken);
        if (result.IsSuccess)
            return View(result.Value);

        ShowToasterErrorMessage(result.Message!);
        return RedirectToAction(nameof(Pages));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditPage(SeoPageEditViewModel model, CancellationToken cancellationToken)
    {
        if (ModelState.IsValid)
        {
            var result = await seoService.SavePageAsync(model, cancellationToken);
            if (result.IsSuccess)
            {
                ShowToasterSuccessMessage(result.Message!);
                return RedirectToAction(nameof(Pages));
            }

            ShowToasterErrorMessage(result.Message!);
        }
        else
        {
            ShowToasterErrorMessage(ModelState.GetModelErrorsAsString());
        }

        await seoService.FillPreviewAsync(model, cancellationToken);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeletePage(int id, CancellationToken cancellationToken)
    {
        Show(await seoService.DeletePageAsync(id, cancellationToken));
        return RedirectToAction(nameof(Pages));
    }

    #endregion

    #region Redirects

    [HttpGet]
    public async Task<IActionResult> Redirects(string? search, int? edit, string? from,
        CancellationToken cancellationToken)
    {
        var model = await seoService.GetRedirectsAsync(search, cancellationToken);
        model.Form = model.Redirects.FirstOrDefault(x => x.Id == edit) as SeoRedirectViewModel
                     ?? new SeoRedirectViewModel { FromPath = from ?? "" };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveRedirect([Bind(Prefix = "Form")] SeoRedirectViewModel form,
        CancellationToken cancellationToken)
    {
        if (ModelState.IsValid)
        {
            var result = await seoService.SaveRedirectAsync(form, cancellationToken);
            Show(result);
            if (result.IsSuccess)
                return RedirectToAction(nameof(Redirects));
        }
        else
        {
            ShowToasterErrorMessage(ModelState.GetModelErrorsAsString());
        }

        var model = await seoService.GetRedirectsAsync(null, cancellationToken);
        model.Form = form;
        return View(nameof(Redirects), model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteRedirect(int id, CancellationToken cancellationToken)
    {
        Show(await seoService.DeleteRedirectAsync(id, cancellationToken));
        return RedirectToAction(nameof(Redirects));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteNotFound(int id, CancellationToken cancellationToken)
    {
        Show(await seoService.DeleteNotFoundAsync(id, cancellationToken));
        return RedirectToAction(nameof(Redirects));
    }

    #endregion

    [HttpGet]
    public async Task<IActionResult> Audit(string? search, string? filter, CancellationToken cancellationToken) =>
        View(await seoService.AuditAsync(search, filter, cancellationToken));

    private void Show(Result result)
    {
        if (result.IsSuccess)
            ShowToasterSuccessMessage(result.Message!);
        else
            ShowToasterErrorMessage(result.Message!);
    }
}
