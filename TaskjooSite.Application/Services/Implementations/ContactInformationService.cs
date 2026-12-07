using TaskjooSite.Application.Mappers.ContactMappings;
using TaskjooSite.Application.Services.Interfaces;
using TaskjooSite.Domain.Contracts;
using TaskjooSite.Domain.ViewModels.Client.ContactUsInformation;
using TaskjooSite.Domain.Shared;
using TaskjooSite.Domain.ViewModels.Admin.ContactUsInformation;

namespace TaskjooSite.Application.Services.Implementations;

public class ContactInformationService(IContactInformationRepository contactInformationRepository):IContactInformationService
{
    #region Admin

    public async Task<Result<AdminUpdateContactUsInformationViewModel>> GetContactUsInformationAsync()
    {
        var contactUsInformation = await contactInformationRepository.GetByIdAsync(1);

        if (contactUsInformation is null)
            return Result.Failure<AdminUpdateContactUsInformationViewModel>(ErrorMessages.NotFoundError);

        return contactUsInformation.MapToAdminEditContactUsInformationViewModel();
    }

    public async Task<Result> UpdateAsync(AdminUpdateContactUsInformationViewModel model)
    {
        if (model.Id < 1)
            return Result.Failure(ErrorMessages.BadRequestError);

        var contactUsInformation = await contactInformationRepository.GetByIdAsync(model.Id);
        if (contactUsInformation is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        contactUsInformation.MapToContactUsInformation(model);

        contactInformationRepository.Update(contactUsInformation);
        await contactInformationRepository.SaveChangesAsync();

        return Result.Success(SuccessMessages.UpdateSuccessfullyDone);
    }

    #endregion

    public async Task<Result<ClientContactInformationViewModel>> GetSiteContactUsInformationAsync()
    {
        var information = await contactInformationRepository.GetByIdAsync(1);
        if (information is null)
            return Result.Failure<ClientContactInformationViewModel>(ErrorMessages.NotFoundError);

        return information.MapToContactUsInformationViewModel();
    }

    public async Task<string?> GetContactSupportNumberAsync()
    {
        var information = await contactInformationRepository.GetByIdAsync(1);
        if (information is not null)
            return information.PhoneNumber;

        return "09389595455";
    }

    public async Task<ClientContactInformationViewModel> GetSiteSideContactInformationAsync()
    {
        var information = await contactInformationRepository.GetByIdAsync(1);
        
        if (information is not null)
            return information.MapToContactUsInformationViewModel();
        
        return new ClientContactInformationViewModel();
    }

    public async Task<ClientContactInformationViewModel?> GetFooterContactInfo()
    {
        var information = await contactInformationRepository.GetByIdAsync(1);
        
        if (information is not null)
            return information.MapToContactUsInformationViewModel();
        
        return new ClientContactInformationViewModel();
        
    }
}