using System.ComponentModel.DataAnnotations;
using TaskjooSite.Domain.Enums.Common;
using TaskjooSite.Domain.ViewModels.Common;


namespace TaskjooSite.Domain.ViewModels.ElectronicSymbol;

public class AdminSideFilterElectronicSymbolViewModel : BasePaging<AdminSideElectronicSymbolViewModel>
{
    [Display(Name = "عنوان"), FilterInput]
    public string? Title { get; set; }

    [Display(Name = "وضعیت حذف"), FilterInput]
    public DeleteStatus DeleteStatus { get; set; }

}