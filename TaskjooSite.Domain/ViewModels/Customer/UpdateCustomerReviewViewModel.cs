using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace TaskjooSite.Domain.ViewModels.Customer;

public class UpdateCustomerReviewViewModel
{
    public int Id { get; set; }
    [Display(Name="نام مشتری")]
    public string Name { get; set; }
    [Display(Name="تصویر")]
    public string ImageName { get; set; }
    [Display(Name="تصویر")]
    public IFormFile? ImageFile { get; set; }
    [Display(Name="نظر مشتری ")]
    public string? Review { get; set; }    
    [Display(Name="عنوان شخص نظردهنده")]
    public string? TitleOfCustomer { get; set; }
}