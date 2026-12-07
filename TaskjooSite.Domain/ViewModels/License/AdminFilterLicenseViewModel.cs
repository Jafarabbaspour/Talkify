using System.ComponentModel.DataAnnotations;
using TaskjooSite.Domain.Enums.Common;
using TaskjooSite.Domain.Shared;
using TaskjooSite.Domain.ViewModels.Common;

namespace TaskjooSite.Domain.ViewModels.License;

public class AdminFilterLicenseViewModel:BasePaging<LicenseViewModel>
{
    [Display(Name = "مرتب سازی بر اساس"), FilterInput]
    public FilterOrderBy FilterOrderBy { get; set; }
    
    
    [Display(Name="وضعیت حذف"), FilterInput]
    public DeleteStatus DeleteStatus { get; set; }
    
    [Display(Name="عنوان "), FilterInput]

    public string Title { get; set; }

}