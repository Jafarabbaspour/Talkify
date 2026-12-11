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

public class CustomerService(ICustomerRepository customerRepository):ICustomerService
{
    public async Task<Result<AdminFilterCustomerViewModel>> FilterAsync(AdminFilterCustomerViewModel filter)
    {
        filter ??= new();

        var conditions = Filter.GenerateConditions<Customer>();
        var orders = Filter.GenerateOrders<Customer>();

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

        await customerRepository.FilterAsync(filter, conditions, x => x.MapToAdminCustomerViewModel(), orders);
        return filter;    }

    public async Task<Result> CreateAsync(CreateCustomerViewModel model)
    {
        var customer = model.MapToCustomer();

           
        #region Add Image

        if (model.Image is not null)
        {
            var guidFileName = Guid.NewGuid().ToString();
            var result = await model.Image.AddImageToServer(FilePaths.CustomerImage, 384, 269, FilePaths.CustomerThumbImage, suggestedFileName: guidFileName);
            if (result.IsFailure)
                return Result.Failure(result.Message);
            customer.Image = result.Value;
        }
        #endregion
        
        await customerRepository.InsertAsync(customer);
        await customerRepository.SaveChangesAsync();

        return Result.Success(SuccessMessages.InsertSuccessfullyDone);    
    }

    public async Task<Result<UpdateCustomerViewModel>> FillModelForUpdateAsync(short id)
    {
        if (id < 1)
            return Result.Failure<UpdateCustomerViewModel>(ErrorMessages.BadRequestError);

        var Customer = await customerRepository.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

        if (Customer is null)
            return Result.Failure<UpdateCustomerViewModel>(ErrorMessages.NotFoundError);

        return Customer.MapToAdminUpdateCustomerViewModel();
        
    }

    public async Task<Result> UpdateAsync(UpdateCustomerViewModel model)
    {
        if (model.Id < 1)
            return Result.Failure(ErrorMessages.BadRequestError);

        var customer = await customerRepository.FirstOrDefaultAsync(x => x.Id == model.Id && !x.IsDeleted);

        if (customer is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        customer.UpdateCustomer(model);

        if (model.ImageFile is not null)
        {
            var result = await model.ImageFile.AddImageToServer(FilePaths.CustomerImage,  384, 269, FilePaths.CustomerThumbImage, deleteFileName: customer.Image);
            if (result.IsFailure)
                return Result.Failure(result.Message);
            customer.Image = result.Value;
        }
        
        customerRepository.Update(customer);
        await customerRepository.SaveChangesAsync();

        return Result.Success(SuccessMessages.UpdateSuccessfullyDone);    
    }

    public async Task<Result> DeleteOrRecoverAsync(short id)
    {
        if (id < 1)
            return Result.Failure(ErrorMessages.SomethingWentWrong);

        var Customer = await customerRepository.GetByIdAsync(id);

        if (Customer is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        var result = customerRepository.SoftDeleteOrRecover(Customer);
        await customerRepository.SaveChangesAsync();

        return result ? Result.Success(SuccessMessages.DeleteSuccess) : Result.Success(SuccessMessages.RecoverSuccess);
    }

    public async Task<Result<List<CustomerViewModel>>> GetBySlugAsync(string slug)
    {
        throw new NotImplementedException();
    }

    public async Task<List<ClientSideCustomerViewModel>> GetCustomersList()

    {
        var customers = await customerRepository.GetAllAsync();

        return customers.Select(c=> c.MapToClientSideCustomer()).ToList(); 
    }
}