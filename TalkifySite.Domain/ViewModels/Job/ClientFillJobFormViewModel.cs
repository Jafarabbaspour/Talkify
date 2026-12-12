using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Shared;

namespace TalkifySite.Domain.ViewModels.Client.Job;

public class ClientFillJobFormViewModel
{
    [Display(Name = "نام و نام خانوادگی")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MaxLength(300, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string Name { get; set; }

    [Display(Name = "شماره موبایل")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MaxLength(20, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string PhoneNumber { get; set; }

    [Display(Name = "توضیحات تکمیلی")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MaxLength(500, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string Description { get; set; }
}
