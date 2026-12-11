using TalkifySite.Domain.Models.Customer;
using TalkifySite.Domain.ViewModels.Customer;

namespace TalkifySite.Application.Mappers.CustomerMappings;

public static class CustomerReviewMapper
{
    #region Admin

    public static CustomerReviewViewModel MapToAdminCustomerReviewViewModel(this CustomerReview model) =>
        new()
        {
            Id = model.Id,
            Name = model.Name,
            ImageName = model.Image,
            Review = model.Review,
            TitleOfCustomer = model.TitleOfCustomer,
            ShowInMainPage = model.ShowInMainPage,
            
        };

    public static CustomerReview MapToCustomerReview(this CreateCustomerReviewViewModel model) =>
        new()
        {
            Name = model.Name,
            Review = model.Review,
            TitleOfCustomer = model.TitleOfCustomer,
        };

    public static UpdateCustomerReviewViewModel MapToAdminUpdateCustomerReviewViewModel(this CustomerReview model) =>
        new()
        {
            Id = model.Id,
            Name = model.Name,
            ImageName = model.Image,
            Review = model.Review,
            TitleOfCustomer = model.TitleOfCustomer,
        };
    
    public static ClientSideCustomerReviewViewModel MapToMainPageCustomerReviewViewModel(this CustomerReview model) =>
        new()
        {
            Id = model.Id,
            Name = model.Name,
            ImageName = model.Image,
            Review = model.Review,
            TitleOfCustomer = model.TitleOfCustomer,
            ShowInMainPage = model.ShowInMainPage,
            
        };

    public static void UpdateCustomerReview(this CustomerReview model, UpdateCustomerReviewViewModel viewModel)
    {
        model.Name = viewModel.Name;
        model.Review = viewModel.Review;
        model.TitleOfCustomer = viewModel.TitleOfCustomer;
    }

    #endregion

    #region Client

    public static CustomerReviewViewModel MapToClientCustomerReviewViewModel(this CustomerReview model) =>
        new()
        {
            Id = model.Id,
            Name = model.Name,
            ImageName = model.Image,
            Review = model.Review,
            TitleOfCustomer = model.TitleOfCustomer,
            ShowInMainPage = model.ShowInMainPage,
            
        };
    #endregion
}