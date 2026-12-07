using TaskjooSite.Domain.Models.Customer;
using TaskjooSite.Domain.Models.Faq;
using TaskjooSite.Domain.ViewModels.Customer;

namespace TaskjooSite.Application.Mappers.CustomerMappings;

public static class CustomerMapper
{
    #region Admin

    public static CustomerViewModel MapToAdminCustomerViewModel(this Customer model) =>
        new()
        {
            Id = model.Id,
            Title = model.Title,
            ImageName = model.Image,
            Url = model.Url
        };

    public static Customer MapToCustomer(this CreateCustomerViewModel model) =>
        new()
        {
           Title = model.Title,
           Url = model.Url,
        };

    public static UpdateCustomerViewModel MapToAdminUpdateCustomerViewModel(this Customer model) =>
        new()
        {
            Id = model.Id,
           Title = model.Title,
           ImageName = model.Image,
           Url = model.Url,
        };

    public static void UpdateCustomer(this Customer model, UpdateCustomerViewModel viewModel)
    {
        model.Title = viewModel.Title;
        model.Url = viewModel.Url;
    }
    
    #endregion

    #region Client

    public static ClientSideCustomerViewModel MapToClientSideCustomer(this Customer model) =>
        new()
        {
            Id = model.Id,
            Title = model.Title,
            ImageName = model.Image,
            Url = model.Url,
        };

    #endregion
}