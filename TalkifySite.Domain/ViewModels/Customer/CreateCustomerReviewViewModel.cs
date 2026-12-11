using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace TalkifySite.Domain.ViewModels.Customer;

public class CreateCustomerReviewViewModel
{
    [Display(Name="نام مشتری")]
    public string Name { get; set; }
    [Display(Name="تصویر")]
    public IFormFile Image { get; set; }
    [Display(Name="نظر مشتری ")]
    public string? Review { get; set; }    
    [Display(Name="عنوان شخص نظردهنده")]
    public string? TitleOfCustomer { get; set; }
    
   
}