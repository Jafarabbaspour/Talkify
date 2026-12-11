using System.ComponentModel.DataAnnotations;

namespace TalkifySite.Domain.Enums.Job;

public enum JobExpirationStatus
{
    [Display(Name = "فعال")] Active,
    [Display(Name = "همه")] All,
    [Display(Name = "منقضی‌شده")] Expired
}