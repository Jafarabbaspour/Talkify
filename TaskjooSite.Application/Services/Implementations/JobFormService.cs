using Microsoft.EntityFrameworkCore;
using TaskjooSite.Application.Mappers.JobMappings;
using TaskjooSite.Application.Services.Interfaces;
using TaskjooSite.Domain.Contracts;
using TaskjooSite.Domain.Enums.Common;
using TaskjooSite.Domain.Enums.Job;
using TaskjooSite.Domain.Models.JobOpportunities;
using TaskjooSite.Domain.ViewModels.Client.Job;
using TaskjooSite.Domain.Shared;
using TaskjooSite.Domain.ViewModels.Admin.Job;

namespace TaskjooSite.Application.Services.Implementations;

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