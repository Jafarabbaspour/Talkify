using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Shared;

namespace TalkifySite.Domain.ViewModels.Admin.Faq;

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