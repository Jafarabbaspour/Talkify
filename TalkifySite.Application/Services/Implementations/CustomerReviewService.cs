using TalkifySite.Application.Extensions;
using TalkifySite.Application.Mappers.CustomerMappings;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Application.Statics;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Enums.Common;
using TalkifySite.Domain.Models.Customer;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Customer;

namespace TalkifySite.Application.Services.Implementations;

public class CustomerReviewService(ICustomerReviewRepository customerReviewRepository) : ICustomerReviewService
{
    public async Task<Result<AdminFilterCustomerReviewViewModel>> FilterAsync(AdminFilterCustomerReviewViewModel filter)
    {
        filter ??= new();

        var conditions = Filter.GenerateConditions<CustomerReview>();
        var orders = Filter.GenerateOrders<CustomerReview>();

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

        await customerReviewRepository.FilterAsync(filter, conditions, x => x.MapToAdminCustomerReviewViewModel(), orders);
        return filter;
    }

    public async Task<Result> CreateAsync(CreateCustomerReviewViewModel model)
    {
        var customerReview = model.MapToCustomerReview();

        
        if (model.Image is not null)
        {
            var result = await model.Image.AddImageToServer(FilePaths.CustomerReviewImage,  384, 269, FilePaths.CustomerThumbImage, deleteFileName: customerReview.Image);
            if (result.IsFailure)
                return Result.Failure(result.Message);
            customerReview.Image = result.Value;
        }
        
        await customerReviewRepository.InsertAsync(customerReview);
        await customerReviewRepository.SaveChangesAsync();

        return Result.Success(SuccessMessages.InsertSuccessfullyDone);
    }

    public async Task<Result<UpdateCustomerReviewViewModel>> FillModelForUpdateAsync(short id)
    {
        if (id < 1)
            return Result.Failure<UpdateCustomerReviewViewModel>(ErrorMessages.BadRequestError);

        var CustomerReview = await customerReviewRepository.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

        if (CustomerReview is null)
            return Result.Failure<UpdateCustomerReviewViewModel>(ErrorMessages.NotFoundError);

        return CustomerReview.MapToAdminUpdateCustomerReviewViewModel();
    }

    public async Task<Result> UpdateAsync(UpdateCustomerReviewViewModel model)
    {
        if (model.Id < 1)
            return Result.Failure(ErrorMessages.BadRequestError);

        var customerReview = await customerReviewRepository.FirstOrDefaultAsync(x => x.Id == model.Id && !x.IsDeleted);

        if (customerReview is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        customerReview.UpdateCustomerReview(model);

        
        if (model.ImageFile is not null)
        {
            var result = await model.ImageFile.AddImageToServer(FilePaths.CustomerReviewImage,  384, 269, FilePaths.CustomerThumbImage, deleteFileName: customerReview.Image);
            if (result.IsFailure)
                return Result.Failure(result.Message);
            customerReview.Image = result.Value;
        }
        
        customerReviewRepository.Update(customerReview);
        await customerReviewRepository.SaveChangesAsync();

        return Result.Success(SuccessMessages.UpdateSuccessfullyDone);
    }

    public async Task<Result> DeleteOrRecoverAsync(short id)
    {
        if (id < 1)
            return Result.Failure(ErrorMessages.SomethingWentWrong);

        var CustomerReview = await customerReviewRepository.GetByIdAsync(id);

        if (CustomerReview is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        var result = customerReviewRepository.SoftDeleteOrRecover(CustomerReview);
        await customerReviewRepository.SaveChangesAsync();

        return result ? Result.Success(SuccessMessages.DeleteSuccess) : Result.Success(SuccessMessages.RecoverSuccess);
    }

    public async Task<Result<List<CustomerReviewViewModel>>> GetBySlugAsync(string slug)
    {
        throw new NotImplementedException();
    }

    public async Task<List<ClientSideCustomerReviewViewModel>> MainPageCustomersReview()
    {
        var reviews =await customerReviewRepository.GetAllAsync(c=>c.ShowInMainPage);
        if (reviews.Count > 0)
        {
            return reviews.Select(r => r.MapToMainPageCustomerReviewViewModel()).ToList();
        }

        return new List<ClientSideCustomerReviewViewModel>();
    }

    public async Task<Result> ShowRemoveInMainPage(short id)
    {
        if (id < 1)
            return Result.Failure(ErrorMessages.SomethingWentWrong);

        var customerReview = await customerReviewRepository.GetByIdAsync(id);

        if (customerReview is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        customerReview.ShowInMainPage = !customerReview.ShowInMainPage;
        customerReviewRepository.Update(customerReview);
        await customerReviewRepository.SaveChangesAsync();

        return Result.Success();    
    }
}