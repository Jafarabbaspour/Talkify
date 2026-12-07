using System.ComponentModel.DataAnnotations;

namespace TaskjooSite.Domain.Enums.EmailSmtp;

public enum EmailSmtpType
{
    [Display(Name = "ساده")]
    Simple,
    [Display(Name = "میل سرور")]
    MailServer
}