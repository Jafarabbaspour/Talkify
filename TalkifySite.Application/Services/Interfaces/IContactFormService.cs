using TalkifySite.Domain.ViewModels.Client.ContactUs;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Admin.ContactUs;

namespace TalkifySite.Application.Services.Interfaces;

public interface IContactFormService
{
    Task<AdminFilterContactViewModel> FilterAsync(AdminFilterContactViewModel adminFilter);
    
    Task<Result> CreateAsync(ClientCreateContactViewModel model);
    
    Task<Result> DeleteOrRecoverAsync(short id);
    
    Task<Result> AnswerAsync(AdminAnswerContactMessageViewModel model);
    
    Task<Result<AdminAnswerContactMessageViewModel>> FillModelForAnswerAsync(short id);
    
    
    

}