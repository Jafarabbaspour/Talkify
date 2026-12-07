using TaskjooSite.Domain.Shared;
using TaskjooSite.Domain.ViewModels.ElectronicSymbol;


namespace TaskjooSite.Application.Services.Interfaces;

public interface IElectronicSymbolService
{
    Task<AdminSideFilterElectronicSymbolViewModel> AdminSideFilterAsync(AdminSideFilterElectronicSymbolViewModel filter);

    Task<Result> CreateSymbolAsync(AdminSideCreateElectronicSymbolViewModel model);

    Task<Result<AdminSideUpdateElectronicSymbolViewModel>> FillModelForEditAsync(short id);

    Task<Result> UpdateSymbolAsync(AdminSideUpdateElectronicSymbolViewModel model);

    Task<Result> DeleteOrRecoverSymbolAsync(short id);
}