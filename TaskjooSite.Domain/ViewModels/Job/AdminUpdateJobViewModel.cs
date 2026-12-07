using System.ComponentModel.DataAnnotations;
using TaskjooSite.Domain.Shared;

namespace TaskjooSite.Domain.ViewModels.Admin.Job;

public class AdminUpdateJobViewModel
{
    public int Id { get; set; }
    
    [Display(Name = "عنوان")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MaxLength(300, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string Title { get; set; }

    
    [Display(Name = "آدرس صفحه")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MaxLength(300,ErrorMessage = ErrorMessages.MaxLengthError)]
    public string Slug { get; set; }
    
    [Display(Name = "توضیحات")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    public string Description { get; set; }
    
    
    [Display(Name = "تاریخ انقضا")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    public string ExpireDate { get; set; }   
}