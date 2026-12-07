using TaskjooSite.Application.Mappers.AboutMappings;
using TaskjooSite.Application.Services.Interfaces;
using TaskjooSite.Domain.Contracts;
using TaskjooSite.Domain.Shared;
using TaskjooSite.Domain.ViewModels.Admin.AboutUs;

namespace TaskjooSite.Application.Services.Implementations;

public class AboutUsService(IAboutRepository aboutRepository) : IAboutUsService
{
    public async Task<Result<AdminUpdateAboutViewModel>> FillModelForUpdateAsync(short id)
    {
        if (id < 1)
            return Result.Failure<AdminUpdateAboutViewModel>(ErrorMessages.BadRequestError);
        var aboutUsUpdate = await aboutRepository.GetByIdAsync(id);

        if (aboutUsUpdate is null)
            return Result.Failure<AdminUpdateAboutViewModel>(ErrorMessages.NullValue);

        return aboutUsUpdate.MapToAdminAboutUsUpdateAsync();
    }

    public async Task<Result> UpdateAsync(AdminUpdateAboutViewModel model)
    {
        var aboutUsUpdate = await aboutRepository.GetByIdAsync(1);

        if (aboutUsUpdate is null)
            return Result.Failure(ErrorMessages.NullValue);

        aboutUsUpdate.MapToAboutUs(model);

        aboutRepository.Update(aboutUsUpdate);

        await aboutRepository.SaveChangesAsync();

        return Result.Success(SuccessMessages.UpdateSuccessfullyDone);
    }

    public async Task<Result<ClientAboutViewModel>> FillModelForShow(short id)
    {
        if (id < 1)
            return Result.Failure<ClientAboutViewModel>(ErrorMessages.BadRequestError);

        var aboutUsShow = await aboutRepository.GetByIdAsync(id);

        if (aboutUsShow is null)
            return Result.Failure<ClientAboutViewModel>(ErrorMessages.NullValue);

        return aboutUsShow.MapToClientAboutUsViewModel();
    }

    public async Task<string?> FooterAboutText()
    {
        var aboutUsShow = await aboutRepository.GetByIdAsync(1);

        if (aboutUsShow is null)
            return null;
        
        return aboutUsShow.TextForFooter;
    }
}