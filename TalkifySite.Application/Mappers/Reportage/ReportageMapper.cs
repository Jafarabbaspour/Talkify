using TalkifySite.Domain.ViewModels.Reportage;
using TalkifySite.Application.Extensions;

namespace TalkifySite.Application.Mappers.Reportage;

public static class ReportageMapper
{
    public static AdminSideReportageViewModel ToAdminSideReportageViewModel(
        this Domain.Models.Reportage.Reportage model) =>
        new()
        {
            Id = model.Id,
            Image = model.Image,
            IsDeleted = model.IsDeleted,
            LinkTitle = model.LinkTitle,
            Placement = model.Placement,
            Title = model.Title,
        };

    public static Domain.Models.Reportage.Reportage ToReportage(this AdminSideCreateReportageViewModel model) =>
        new()
        {
            Title = model.Title,
            Placement = model.Placement!.Value, // [Required] on the view model
            Description = model.Description,
            LinkTitle = model.LinkTitle,
            LinkAddress = model.LinkAddress,
        };

    public static AdminSideUpdateReportageViewModel ToAdminSideUpdateReportageViewModel(
        this Domain.Models.Reportage.Reportage model) =>
        new()
        {
            Id = model.Id,
            LinkAddress = model.LinkAddress,
            Description = model.Description,
            FromDate = model.FromDate?.ToShamsi(),
            ToDate = model.ToDate?.ToShamsi(),
            ImageName = model.Image,
            LinkTitle = model.LinkTitle,
            Placement = model.Placement,
            Title = model.Title
        };

    public static void UpdateReportage(this AdminSideUpdateReportageViewModel model, Domain.Models.Reportage.Reportage reportage)
    {
        reportage.LinkAddress = model.LinkAddress;
        reportage.Description = model.Description;
        reportage.LinkTitle = model.LinkTitle;
        reportage.Placement = model.Placement!.Value; // [Required] on the view model
        reportage.Title = model.Title;
        reportage.Image = model.ImageName;
    }
}