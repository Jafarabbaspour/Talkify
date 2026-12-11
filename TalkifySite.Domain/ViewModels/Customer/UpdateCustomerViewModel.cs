using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace TalkifySite.Domain.ViewModels.Customer;

public class UpdateCustomerViewModel
{
    public int Id { get; set; }
    [Display(Name="نام مشتری")]
    public string Title { get; set; }
    [Display(Name="تصویر")]
    public string ImageName { get; set; }    
    [Display(Name="تصویر")]
    public IFormFile? ImageFile { get; set; }
    [Display(Name="لینک مرتبط")]
    public string? Url { get; set; }
}