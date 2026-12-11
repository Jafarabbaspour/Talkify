using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Shared;

namespace TalkifySite.Domain.ViewModels.Admin.ContactUs;

public class AdminAnswerContactMessageViewModel
{
    public int Id { get; set; }

    [Display(Name = "عنوان")] 
    public string Subject { get; set; }

    [Display(Name = "ایمیل")] public string Email { get; set; }

    [Display(Name = "پیام کاربر")]
    [MaxLength(2500, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string UserMessage { get; set; }

    [Display(Name = "پاسخ")]
    [MaxLength(2500, ErrorMessage = ErrorMessages.MaxLengthError)]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    public string Answer { get; set; }    

    [Display(Name = "تاریخ ایجاد")] public string Createdate { get; set; }
}