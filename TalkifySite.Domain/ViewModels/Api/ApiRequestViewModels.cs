using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Enums.Api;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Common;

namespace TalkifySite.Domain.ViewModels.Api;

public class ClientApiRequestViewModel
{
    [Display(Name = "نوع اشتراک")]
    [EnumDataType(typeof(ApiPlanType), ErrorMessage = ErrorMessages.NotValid)]
    public ApiPlanType Plan { get; set; } = ApiPlanType.OneYear;

    [Display(Name = "شماره موبایل")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [RegularExpression(SiteRegex.MobileRegex, ErrorMessage = ErrorMessages.NotValid)]
    public string Mobile { get; set; } = null!;

    [Display(Name = "توضیحات شما")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MaxLength(2000, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string UserDescription { get; set; } = null!;
}

public class AdminFilterApiRequestViewModel : BasePaging<AdminApiRequestViewModel>
{
    /// <summary>One request, as opened from its notification.</summary>
    public int? RequestId { get; set; }

    [Display(Name = "شماره موبایل")]
    public string? Mobile { get; set; }

    [Display(Name = "نوع اشتراک")]
    public ApiPlanType? Plan { get; set; }

    [Display(Name = "وضعیت")]
    public ApiRequestStatus? Status { get; set; }

    public bool HasFilters() => RequestId is not null || !string.IsNullOrWhiteSpace(Mobile) || Plan is not null || Status is not null;
}

public class AdminApiRequestViewModel
{
    public int Id { get; set; }
    public ApiPlanType Plan { get; set; }
    public string Mobile { get; set; } = null!;
    public int? UserId { get; set; }
    public string UserDescription { get; set; } = null!;
    public ApiRequestStatus Status { get; set; }
    public long? ContractAmount { get; set; }
    public string? ContractDetails { get; set; }
    public string? Note { get; set; }
    public string? SmsText { get; set; }
    public DateTime CreatedDate { get; set; }
}

public class AdminApiSmsViewModel
{
    public int Id { get; set; }
    public string? Mobile { get; set; }
    public string? UserDescription { get; set; }

    [Display(Name = "متن پیامک")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MaxLength(500, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string SmsText { get; set; } = null!;
}

public class AdminApiNoteViewModel
{
    public int Id { get; set; }
    public string? Mobile { get; set; }
    public string? UserDescription { get; set; }

    [Display(Name = "نتیجه ارتباط")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MaxLength(2000, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string Note { get; set; } = null!;

    [Display(Name = "وضعیت")]
    public ApiRequestStatus Status { get; set; } = ApiRequestStatus.ConnectionWithUserEstablished;

    [Display(Name = "مبلغ قرارداد (تومان)")]
    public long? ContractAmount { get; set; }

    [Display(Name = "جزئیات قرارداد")]
    [MaxLength(4000, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string? ContractDetails { get; set; }
}
