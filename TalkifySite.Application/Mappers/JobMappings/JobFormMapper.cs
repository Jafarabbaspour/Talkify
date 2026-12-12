using TalkifySite.Domain.Models.JobOpportunities;
using TalkifySite.Domain.ViewModels.Admin.Job;
using TalkifySite.Domain.ViewModels.Client.Job;

namespace TalkifySite.Application.Mappers.JobMappings;

public static class JobFormMapper
{
    public static JobForm MapToJobForm(this ClientFillJobFormViewModel model, int jobOpportunityId) =>
        new()
        {
            Name = model.Name.Trim(),
            Description = model.Description.Trim(),
            PhoneNumber = model.PhoneNumber,
            JobOpportunityId = jobOpportunityId,
            CreatedDate = DateTime.Now
        };

    public static AdminJobFormViewModel MapToAdminJobFormViewModel(this JobForm model) =>
        new()
        {
            Id = model.Id,
            Name = model.Name,
            Description = model.Description,
            PhoneNumber = model.PhoneNumber,
            JobOpportunityId = model.JobOpportunityId,
            JobTitle = model.JobOpportunity.Title,
            CreatedDate = model.CreatedDate,
            IsDeleted = model.IsDeleted
        };
}
