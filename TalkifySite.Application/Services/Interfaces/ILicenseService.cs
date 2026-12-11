using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.License;

namespace TalkifySite.Application.Services.Interfaces;

public interface ILicenseService
{
    Task<Result<AdminFilterLicenseViewModel>> FilterAsync(AdminFilterLicenseViewModel filter);

    Task<Result> CreateAsync(CreateLicenseViewModel model);

    Task<Result<UpdateLicenseViewModel>> FillModelForUpdateAsync(short id);

    Task<Result> UpdateAsync(UpdateLicenseViewModel model);
    Task<Result> DeleteOrRecoverAsync(short id);
    Task<Result<List<LicenseViewModel>>> GetBySlugAsync(string slug);
}