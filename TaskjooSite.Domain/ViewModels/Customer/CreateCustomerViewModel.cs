using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace TaskjooSite.Domain.ViewModels.Customer;

public class CreateCustomerViewModel
{
    [Display(Name="نام مشتری")]
    public string Title { get; set; }
    [Display(Name="تصویر")]
    public IFormFile Image { get; set; }
    [Display(Name="لینک مرتبط")]
    public string? Url { get; set; }    
   
    
   
}