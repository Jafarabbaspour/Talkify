using TaskjooSite.Domain.ViewModels.Client.ContactUsInformation;
using TaskjooSite.Domain.Shared;
using TaskjooSite.Domain.ViewModels.Admin.ContactUsInformation;

namespace TaskjooSite.Application.Services.Interfaces;

public interface IContactInformationService
{
    Task<Result<AdminUpdateContactUsInformationViewModel>> GetContactUsInformationAsync();
    Task<Result> UpdateAsync(AdminUpdateContactUsInformationViewModel model);
    Task<Result<ClientContactInformationViewModel>> GetSiteContactUsInformationAsync();
    Task<string?> GetContactSupportNumberAsync();
    Task<ClientContactInformationViewModel> GetSiteSideContactInformationAsync();
    Task<ClientContactInformationViewModel?> GetFooterContactInfo();
}