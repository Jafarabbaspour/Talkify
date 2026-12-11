using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace TalkifySite.Domain.ViewModels.Subscribe;

public class AddSubscriberViewModel
{
    [Required(ErrorMessage = "ایمیل را وارد کنید")]
    [EmailAddress(ErrorMessage = "ایمیل معتبر نیست")]
    [MaxLength(100, ErrorMessage = "ایمیل خیلی طولانی است")]
    public string Email { get; set; }
}