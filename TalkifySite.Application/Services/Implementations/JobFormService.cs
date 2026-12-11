using Microsoft.EntityFrameworkCore;
using TalkifySite.Application.Mappers.JobMappings;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Enums.Common;
using TalkifySite.Domain.Enums.Job;
using TalkifySite.Domain.Models.JobOpportunities;
using TalkifySite.Domain.ViewModels.Client.Job;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Admin.Job;

namespace TalkifySite.Application.Services.Implementations;

public class JobFormService(IJobFormRepository jobFormRepository):IJobFormService
{
    public async Task<Result> FillJobFormAsync(ClientFillJobFormViewModel model)
    {
        
        var job = model.MapToJobForm();

        await jobFormRepository.InsertAsync(job);
        await jobFormRepository.SaveChangesAsync();

        return Result.Success(SuccessMessages.SuccessfullyDone);    
    }

    public async Task<Result<AdminFilterJobFormsViewModel>> FilterJobForm(AdminFilterJobFormsViewModel filter)
    {
        filter ??= new();

        var conditions = Filter.GenerateConditions<JobForm>();
        var orders = Filter.GenerateOrders<JobOpportunity>();

        var currentDate = DateTime.Now;

        #region Filter

        if (!string.IsNullOrEmpty(filter.Title))
            conditions.Add(x => EF.Functions.Like(x.JobOpportunity.Title, $"%{filter.Title.Trim()}%"));
        
        switch (filter.DeleteStatus)
        {
            case DeleteStatus.NotDeleted:
                conditions.Add(x => !x.IsDeleted);
                break;
            case DeleteStatus.All:
                break;
            case DeleteStatus.Deleted:
                conditions.Add(x => x.IsDeleted);
                break;
        }
        
        switch (filter.FilterOrderBy)
        {
            case FilterOrderBy.Descending:
                orders.Add(x => x.CreatedDate, FilterOrderBy.Descending);
                break;

            case FilterOrderBy.Ascending:
                orders.Add(x => x.CreatedDate);
                break;
        }

        #endregion

        await jobFormRepository.FilterAsync(filter, conditions, x => x.MapToAdminJobFormViewModel());
        return filter;    
    }
}