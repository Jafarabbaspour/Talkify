using TalkifySite.Domain.ViewModels.ElectronicSymbol;

namespace TalkifySite.Application.Mappers.ElectronicSymbol;

public static class ElectronicSymbolMapper
{
    public static AdminSideElectronicSymbolViewModel ToAdminSideElectronicSymbolViewModel(
        this Domain.Models.ElectronicSymbol.ElectronicSymbol model) =>
        new()
        {
            Id = model.Id,
            IsDeleted = model.IsDeleted,
            Order = model.Order,
            Image = model.Image,
            Title = model.Title,
            Url = model.Url

        };

    public static Domain.Models.ElectronicSymbol.ElectronicSymbol ToElectronicSymbol(
        this AdminSideCreateElectronicSymbolViewModel model) =>
        new()
        {
            Order = model.Order,
            Title = model.Title,
            Url = model.Url
        };

    public static AdminSideUpdateElectronicSymbolViewModel ToAdminSideUpdateElectronicSymbolViewModel(
        this Domain.Models.ElectronicSymbol.ElectronicSymbol model) =>
        new()
        {
            Id = model.Id,
            Order = model.Order,
            Url = model.Url,
            ImageName = model.Image,
            Title = model.Title
        };

    public static void UpdateElectronicSymbol(this AdminSideUpdateElectronicSymbolViewModel model,
        Domain.Models.ElectronicSymbol.ElectronicSymbol symbol)
    {
        symbol.Title = model.Title;
        symbol.Url = model.Url;
        symbol.Order = model.Order;
        symbol.Image = model.ImageName;
    }
}