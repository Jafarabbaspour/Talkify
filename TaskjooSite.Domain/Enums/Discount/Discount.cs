using System.ComponentModel.DataAnnotations;

namespace TaskjooSite.Domain.Enums.Discount;

public enum FilterDiscountActiveType
{
    [Display(Name = "فعال")]
    Active,
    [Display(Name = "غیرفعال")]
    NotActive,
    [Display(Name = "همه")]
    All
   
}

public enum DiscountActiveType
{
    [Display(Name = "فعال")]
    Active,
    [Display(Name = "غیرفعال")]
    NotActive,
}