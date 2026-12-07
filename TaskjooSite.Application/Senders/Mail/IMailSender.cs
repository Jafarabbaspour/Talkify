using TaskjooSite.Domain.Enums.EmailSmtp;

namespace TaskjooSite.Application.Senders.Mail
{
    public interface IMailSender
    {
        Task<bool> SendAsync(string to, string subject, string body,EmailSmtpType smtpType=EmailSmtpType.Simple);
        
        Task<bool> SendAsync(string[] to, string subject, string body,EmailSmtpType smtpType=EmailSmtpType.Simple);
    }
}