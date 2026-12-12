using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using TalkifySite.Application.Extensions;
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

public partial class JobFormService(IJobFormRepository jobFormRepository, IJobRepository jobRepository) : IJobFormService
{
    [GeneratedRegex(@"^09\d{9}$")]
    private static partial Regex Mobile();

    public async Task<Result> FillJobFormAsync(string slug, ClientFillJobFormViewModel model)
    {
        model.PhoneNumber = model.PhoneNumber.Trim().ConvertToEnglishNumber();
        if (!Mobile().IsMatch(model.PhoneNumber))
            return Result.Failure("شماره موبایل معتبر نیست");

        var today = DateTime.Now.Date;
        var job = await jobRepository.FirstOrDefaultAsync(x =>
            x.Slug == slug && !x.IsDeleted && (x.ExpirationDate == null || x.ExpirationDate >= today));
        if (job is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        if (await jobFormRepository.AnyAsync(x => x.JobOpportunityId == job.Id && x.PhoneNumber == model.PhoneNumber && !x.IsDeleted))
            return AlreadySent();

        await jobFormRepository.InsertAsync(model.MapToJobForm(job.Id));
        try
        {
            await jobFormRepository.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return AlreadySent(); // the unique index: the same form was sent twice at the same moment
        }

        return Result.Success("درخواست شما ثبت شد");

        static Result AlreadySent() => Result.Failure("برای این موقعیت قبلاً با این شماره درخواست ثبت شده است");
    }

    public async Task<Result> DeleteOrRecoverAsync(int id)
    {
        var form = await jobFormRepository.GetByIdAsync(id);
        if (form is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        var deleted = jobFormRepository.SoftDeleteOrRecover(form);
        try
        {
            await jobFormRepository.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Result.Failure("همین شماره درخواست فعال دیگری برای این موقعیت دارد");
        }

        return Result.Success(deleted ? SuccessMessages.DeleteSuccess : SuccessMessages.RecoverSuccess);
    }

    public async Task<Result<AdminFilterJobFormsViewModel>> FilterJobForm(AdminFilterJobFormsViewModel filter)
    {
        filter ??= new();

        var conditions = Filter.GenerateConditions<JobForm>();
        var orders = Filter.GenerateOrders<JobForm>();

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

        await jobFormRepository.FilterAsync(filter, conditions, x => x.MapToAdminJobFormViewModel(), orders,
            includes: [nameof(JobForm.JobOpportunity)]);
        return filter;    
    }
}