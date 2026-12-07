using TaskjooSite.Domain.ViewModels.Client.ContactUs;
using TaskjooSite.Domain.Shared;
using TaskjooSite.Domain.ViewModels.Admin.ContactUs;

namespace TaskjooSite.Application.Services.Interfaces;

public interface IContactFormService
{
    Task<AdminFilterContactViewModel> FilterAsync(AdminFilterContactViewModel adminFilter);
    
    Task<Result> CreateAsync(ClientCreateContactViewModel model);
    
    Task<Result> DeleteOrRecoverAsync(short id);
    
    Task<Result> AnswerAsync(AdminAnswerContactMessageViewModel model);
    
    Task<Result<AdminAnswerContactMessageViewModel>> FillModelForAnswerAsync(short id);
    
    
    

}