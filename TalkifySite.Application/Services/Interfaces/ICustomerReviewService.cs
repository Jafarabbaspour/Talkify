using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Customer;


namespace TalkifySite.Application.Services.Interfaces;

public interface ICustomerReviewService
{
    Task<Result<AdminFilterCustomerReviewViewModel>> FilterAsync(AdminFilterCustomerReviewViewModel filter);

    Task<Result> CreateAsync(CreateCustomerReviewViewModel model);

    Task<Result<UpdateCustomerReviewViewModel>> FillModelForUpdateAsync(short id);

    Task<Result> UpdateAsync(UpdateCustomerReviewViewModel model);
    Task<Result> DeleteOrRecoverAsync(short id);
    Task<Result<List<CustomerReviewViewModel>>> GetBySlugAsync(string slug);
    Task<List<ClientSideCustomerReviewViewModel>> MainPageCustomersReview();
    Task<Result> ShowRemoveInMainPage(short id);
}