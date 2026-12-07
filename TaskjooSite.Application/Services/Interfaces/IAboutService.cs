using TaskjooSite.Domain.Shared;
using TaskjooSite.Domain.ViewModels.Admin.AboutUs;

namespace TaskjooSite.Application.Services.Interfaces;

public interface IAboutUsService
{
    Task<Result<AdminUpdateAboutViewModel>> FillModelForUpdateAsync(short id);
    
    Task<Result> UpdateAsync(AdminUpdateAboutViewModel model);
    Task<Result<ClientAboutViewModel>> FillModelForShow(short id);
    Task<string?> FooterAboutText();
}