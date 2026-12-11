using System.ComponentModel.DataAnnotations;

namespace TalkifySite.Domain.ViewModels.Client.ContactUsInformation;

public class ClientContactInformationViewModel
{
    
    public int Id { get; set; }
    [MaxLength(200)]
    [Display(Name = "ایمیل")]
    [DataType(dataType: DataType.EmailAddress)]
    public string? Email { get; set; }
    [MaxLength(200)]
    [Display(Name = "مدیریت")]
    public string TimeToContact { get; set; }

    [Display(Name = "تلفن")]
    public string PhoneNumber { get; set; }
    [MaxLength(500)]
    [Display(Name = "آدرس")]
    public string? Address { get; set; }
  
}
