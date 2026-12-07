using System.ComponentModel.DataAnnotations;
using TaskjooSite.Domain.Enums.Common;
using TaskjooSite.Domain.Enums.Discount;
using TaskjooSite.Domain.Shared;
using TaskjooSite.Domain.ViewModels.Common;

namespace TaskjooSite.Domain.ViewModels.Discount;

public class AdminFilterDiscountViewModel:BasePaging<DiscountViewModel>
{
    [Display(Name = "مرتب سازی بر اساس"), FilterInput]
    public FilterOrderBy FilterOrderBy { get; set; }
    
    [Display(Name="وضعیت حذف"), FilterInput]
    public DeleteStatus DeleteStatus { get; set; }
    
    [Display(Name="عنوان"), FilterInput]
    public string? Title { get; set; }
    
    [Display(Name="کد"), FilterInput]
    public string? Code { get; set; }
    
    [Display(Name="وضعیت"), FilterInput]
    public FilterDiscountActiveType ActiveType { get; set; }
    
    [Display(Name="از تاریخ"), FilterInput]
    public string? StartDate { get; set; }
    
    [Display(Name="تا تاریخ"), FilterInput]
    public string? EndDate { get; set; }

}