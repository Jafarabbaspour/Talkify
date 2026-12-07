using TaskjooSite.Application.Mappers.PlanMappings;
using TaskjooSite.Application.Services.Interfaces;
using TaskjooSite.Domain.Contracts;
using TaskjooSite.Domain.Enums.Common;
using TaskjooSite.Domain.Enums.Plan;
using TaskjooSite.Domain.Models.Plan;
using TaskjooSite.Domain.Shared;
using TaskjooSite.Domain.ViewModels.License;

namespace TaskjooSite.Application.Services.Implementations;

public class PlanService(IPlanRepository planRepository) : IPlanService
{
    public async Task<Result<AdminFilterPlansViewModel>> FilterAsync(AdminFilterPlansViewModel filter)
    {
        filter ??= new();

        var conditions = Filter.GenerateConditions<Plan>();
        var orders = Filter.GenerateOrders<Plan>();

        #region Filter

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

        await planRepository.FilterAsync(filter, conditions, x => x.MapToAdminPlanViewModel(), orders);
        return filter;
    }

    public async Task<Result> CreateAsync(CreatePlanViewModel model)
    {
        var plan = model.MapToPlan();

        await planRepository.InsertAsync(plan);
        await planRepository.SaveChangesAsync();

        return Result.Success(SuccessMessages.InsertSuccessfullyDone);
    }

    public async Task<Result<UpdatePlanViewModel>> FillModelForUpdateAsync(short id)
    {
        if (id < 1)
            return Result.Failure<UpdatePlanViewModel>(ErrorMessages.BadRequestError);

        var plan = await planRepository.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

        if (plan is null)
            return Result.Failure<UpdatePlanViewModel>(ErrorMessages.NotFoundError);

        return plan.MapToAdminUpdatePlanViewModel();
    }

    public async Task<Result> UpdateAsync(UpdatePlanViewModel model)
    {
        if (model.Id < 1)
            return Result.Failure(ErrorMessages.BadRequestError);

        var plan = await planRepository.FirstOrDefaultAsync(x => x.Id == model.Id && !x.IsDeleted);

        if (plan is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        plan.UpdatePlan(model);

        planRepository.Update(plan);
        await planRepository.SaveChangesAsync();

        return Result.Success(SuccessMessages.UpdateSuccessfullyDone);
    }

    public async Task<Result> DeleteOrRecoverAsync(short id)
    {
        if (id < 1)
            return Result.Failure(ErrorMessages.SomethingWentWrong);

        var plan = await planRepository.GetByIdAsync(id);

        if (plan is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        var result = planRepository.SoftDeleteOrRecover(plan);
        await planRepository.SaveChangesAsync();

        return result ? Result.Success(SuccessMessages.DeleteSuccess) : Result.Success(SuccessMessages.RecoverSuccess);
    }

    public async Task<Result<List<PlanViewModel>>> GetBySlugAsync(string slug)
    {
        throw new NotImplementedException();
    }

    public async Task<IEnumerable<ClientSidePlanViewModel>> ClientSidePlans()
    {
        string[] includes =
        [
            nameof(Plan.PlanItems), $"{nameof(Plan.PlanItems)}." +
                                    $"{nameof(PlanItem.OptionsOfItem)}." +
                                    $"{nameof(PlanItemOptionOfSoftware.OptionOfSoftware)}"
        ];
        
        var plan = await planRepository.GetAllAsync(p=>!p.IsDeleted ,includes:includes );
        return plan.Select(p=> p.MapToClientPlanViewModel()) ;
    }

    public async Task<IEnumerable<ClientSideMainPagePlanViewModel>> ClientSideMainPagePlans()
    {
        string[] includes =
        [
            nameof(Plan.PlanItems),
            $"{nameof(Plan.PlanItems)}.{nameof(PlanItem.OptionsOfItem)}.{nameof(PlanItemOptionOfSoftware.OptionOfSoftware)}"
        ];

        var plans = await planRepository.GetAllAsync(
            p => !p.IsDeleted,
            includes: includes);

        return plans.Select(p => p.MapToClientMainPagePlanViewModel());
    }
}