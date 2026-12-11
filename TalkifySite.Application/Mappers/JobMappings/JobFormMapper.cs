using TalkifySite.Application.Extensions;
using TalkifySite.Domain.Models.JobOpportunities;
using TalkifySite.Domain.ViewModels.Admin.Job;
using TalkifySite.Domain.ViewModels.Client.Job;

namespace TalkifySite.Application.Mappers.JobMappings;

public static class JobFormMapper
{
    #region Admin

    public static JobForm MapToJobForm(this ClientFillJobFormViewModel model) =>
        new()
        {
            Name = model.Name,
            Description = model.Description,
            PhoneNumber = model.PhoneNumber,
            JobOpportunityId = model.JobOpportunityId,
        };

    public static AdminJobFormViewModel MapToAdminJobFormViewModel(this JobForm model) =>
        new()
        {
            Id = model.Id,
            Name = model.Name,
            Description = model.Description,
            PhoneNumber = model.PhoneNumber,
            JobOpportunityId = model.JobOpportunityId,
        };

    #endregion
}