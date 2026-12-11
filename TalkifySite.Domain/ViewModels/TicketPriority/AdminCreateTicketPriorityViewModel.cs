using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Shared;

namespace TalkifySite.Domain.ViewModels.Admin.TicketPriority;

public class AdminCreateTicketPriorityViewModel
{
    [Display(Name = "عنوان")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MaxLength(60, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string Title { get; set; }
}