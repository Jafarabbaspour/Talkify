using TalkifySite.Application.Mappers.PlanMappings;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Enums.Common;
using TalkifySite.Domain.Enums.Plan;
using TalkifySite.Domain.Models.Plan;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.License;

namespace TalkifySite.Application.Services.Implementations;

public class PlanService(IPlanRepository planRepository, IDiscountService discounts) : IPlanService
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

    public async Task<IEnumerable<ClientSidePlanViewModel>> ClientSidePlans(int userId = 0)
    {
        string[] includes =
        [
            nameof(Plan.PlanItems), $"{nameof(Plan.PlanItems)}." +
                                    $"{nameof(PlanItem.OptionsOfItem)}." +
                                    $"{nameof(PlanItemOptionOfSoftware.OptionOfSoftware)}"
        ];
        
        var plan = await planRepository.GetAllAsync(p=>!p.IsDeleted ,includes:includes );
        var models = plan.OrderBy(p => p.Product).ThenBy(p => p.Id).Select(p => p.MapToClientPlanViewModel()).ToList();

        var off = await discounts.AutomaticAmountsAsync(
            models.SelectMany(p => p.PlanItems.Select(i => (p.Id, i.Id, i.Price))).ToList(), userId);
        foreach (var item in models.SelectMany(p => p.PlanItems))
            item.DiscountAmount = off[item.Id];

        return models;
    }
}