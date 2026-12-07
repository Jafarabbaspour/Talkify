using System.ComponentModel.DataAnnotations;
using TaskjooSite.Domain.Shared;

namespace TaskjooSite.Domain.ViewModels.Admin.Faq;

public class AdminUpdateFaqViewModel
{
    public int Id { get; set; }

    
    [Display(Name = "پرسش")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MaxLength(600, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string Question { get; set; }    
    
    
    [Display(Name = "پاسخ")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MaxLength(700, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string Answer { get; set; }
}