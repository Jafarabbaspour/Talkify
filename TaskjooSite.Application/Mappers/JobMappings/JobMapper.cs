using TaskjooSite.Application.Extensions;
using TaskjooSite.Domain.Models.JobOpportunities;
using TaskjooSite.Domain.ViewModels.Admin.Job;
using TaskjooSite.Domain.ViewModels.Client.Job;

namespace TaskjooSite.Application.Mappers.JobMappings;

public static class JobMapper
{
    #region Admin

    public static JobOpportunity MapToJob(this AdminCreateJobViewModel model) =>
        new()
        {
            Title = model.Title,
            Description = model.Description,
            Slug = model.Slug.Trim().ToLower(),
            ExpirationDate = model.ExpirationDate.ToMiladiDateTime(),
        };

    public static AdminJobViewModel MapToAdminJobViewModel(this JobOpportunity model) =>
        new()
        {
            Id = model.Id,
            Title = model.Title,
            ExpireDate = model.ExpirationDate.GetValueOrDefault().ToShamsi(),
            IsDeleted = model.IsDeleted
        };

    public static AdminUpdateJobViewModel MapToAdminUpdateJobViewModel(this JobOpportunity model) =>
        new()
        {
            Id = model.Id,
            Title = model.Title,
            Description = model.Description,
            ExpireDate = model.ExpirationDate.GetValueOrDefault().ToShamsi(),
            Slug = model.Slug.Trim().ToLower(),
        };

    public static void MapToJob(this JobOpportunity model, AdminUpdateJobViewModel viewModel)
    {
        model.Id = viewModel.Id;
        model.Title = viewModel.Title;
        model.Description = viewModel.Description;
        model.Slug = viewModel.Slug.Trim().ToLower();
        model.ExpirationDate = model.ExpirationDate;
    }

    #endregion

    #region Client

    public static ClientJobViewModel MapToClientJobViewModel(this JobOpportunity model) =>
        new()
        {
            Id = model.Id,
            Title = model.Title,
            Description = model.Description,
            Slug = model.Slug.Trim().ToLower(),
            ExpireDate = model.ExpirationDate.GetValueOrDefault().ToShamsi()
        };

    public static ClientJobDetailsViewModel MapToClientJobDetailsViewModel(this JobOpportunity model) =>
        new()
        {
            Id = model.Id,
            Title = model.Title,
            Description = model.Description,
            ExpireDate = model.ExpirationDate.GetValueOrDefault().ToShamsi(),
           Slug = model.Slug.Trim().ToLower(),
        };

    #endregion
}