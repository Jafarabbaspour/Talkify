using System.ComponentModel.DataAnnotations;

namespace TalkifySite.Domain.Enums.EmailSmtp;

public enum EmailSmtpType
{
    [Display(Name = "ساده")]
    Simple,
    [Display(Name = "میل سرور")]
    MailServer
}