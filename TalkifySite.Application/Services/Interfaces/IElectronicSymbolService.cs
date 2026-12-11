using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.ElectronicSymbol;


namespace TalkifySite.Application.Services.Interfaces;

public interface IElectronicSymbolService
{
    Task<AdminSideFilterElectronicSymbolViewModel> AdminSideFilterAsync(AdminSideFilterElectronicSymbolViewModel filter);

    Task<Result> CreateSymbolAsync(AdminSideCreateElectronicSymbolViewModel model);

    Task<Result<AdminSideUpdateElectronicSymbolViewModel>> FillModelForEditAsync(short id);

    Task<Result> UpdateSymbolAsync(AdminSideUpdateElectronicSymbolViewModel model);

    Task<Result> DeleteOrRecoverSymbolAsync(short id);

    Task<List<AdminSideElectronicSymbolViewModel>> GetAllForSiteAsync();
}