using TalkifySite.Application.Extensions;
using TalkifySite.Domain.Models.SiteAlerts;
using TalkifySite.Domain.ViewModels.Admin.SiteAlerts;

namespace TalkifySite.Application.Mappers.SiteAlertMappings;

public static class SiteAlertMapper
{
    public static AdminSiteAlertViewModel MapToAdminSiteAlertViewModel(this SiteAlert model) =>
        new()
        {
            Id = model.Id,
            Type = model.Type,
            Destination = model.Destination,
            ShowInAllSitePages = model.ShowInAllSitePages,
            ShowInAllUserpanelPages = model.ShowInAllUserpanelPages,
            Text = model.Text.ToPlainText(),
            CreatedDate = model.CreatedDate,
            IsDeleted = model.IsDeleted
        };

    public static SiteAlert MapToSiteAlert(this AdminSaveSiteAlertViewModel model)
    {
        var alert = new SiteAlert();
        alert.UpdateSiteAlert(model);
        return alert;
    }

    public static AdminSaveSiteAlertViewModel MapToAdminSaveSiteAlertViewModel(this SiteAlert model) =>
        new()
        {
            Id = model.Id,
            Type = model.Type,
            Destination = model.Destination,
            ShowInAllSitePages = model.ShowInAllSitePages,
            ShowInAllUserpanelPages = model.ShowInAllUserpanelPages,
            Text = model.Text
        };

    public static void UpdateSiteAlert(this SiteAlert model, AdminSaveSiteAlertViewModel viewModel)
    {
        model.Type = viewModel.Type!.Value; // [Required] on the view model
        model.Destination = viewModel.Destination;
        model.ShowInAllSitePages = viewModel.ShowInAllSitePages;
        model.ShowInAllUserpanelPages = viewModel.ShowInAllUserpanelPages;
        model.Text = viewModel.Text;
    }

    // the text comes from the admin rich text editor: keep only its safe html
    public static ClientSiteAlertViewModel MapToClientSiteAlertViewModel(this SiteAlert model) =>
        new() { Type = model.Type, Text = model.Text.SanitizeText() };
}
