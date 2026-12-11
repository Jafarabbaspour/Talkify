using TalkifySite.Domain.ViewModels.Client.ContactUsInformation;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Admin.ContactUsInformation;

namespace TalkifySite.Application.Services.Interfaces;

public interface IContactInformationService
{
    Task<Result<AdminUpdateContactUsInformationViewModel>> GetContactUsInformationAsync();
    Task<Result> UpdateAsync(AdminUpdateContactUsInformationViewModel model);
    Task<Result<ClientContactInformationViewModel>> GetSiteContactUsInformationAsync();
    Task<string?> GetContactSupportNumberAsync();
    Task<ClientContactInformationViewModel> GetSiteSideContactInformationAsync();
    Task<ClientContactInformationViewModel?> GetFooterContactInfo();
}