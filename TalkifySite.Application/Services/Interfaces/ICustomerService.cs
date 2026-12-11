using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Customer;

namespace TalkifySite.Application.Services.Interfaces;

public interface ICustomerService
{

    Task<Result<AdminFilterCustomerViewModel>> FilterAsync(AdminFilterCustomerViewModel filter);

    Task<Result> CreateAsync(CreateCustomerViewModel model);

    Task<Result<UpdateCustomerViewModel>> FillModelForUpdateAsync(short id);

    Task<Result> UpdateAsync(UpdateCustomerViewModel model);
    Task<Result> DeleteOrRecoverAsync(short id);
    Task<Result<List<CustomerViewModel>>> GetBySlugAsync(string slug);

    Task<List<ClientSideCustomerViewModel>> GetCustomersList();
}