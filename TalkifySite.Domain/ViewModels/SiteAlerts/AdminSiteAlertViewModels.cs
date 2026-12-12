using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Enums.Common;
using TalkifySite.Domain.Enums.SiteAlerts;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Common;

namespace TalkifySite.Domain.ViewModels.Admin.SiteAlerts;

/// <summary>Create and update form. Id is 0 on create.</summary>
public class AdminSaveSiteAlertViewModel : IValidatableObject
{
    public int Id { get; set; }

    [Display(Name = "نوع هشدار")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [EnumDataType(typeof(SiteAlertType), ErrorMessage = ErrorMessages.RequiredError)]
    public SiteAlertType? Type { get; set; }

    [Display(Name = "محل نمایش")]
    [EnumDataType(typeof(SiteAlertDestination), ErrorMessage = ErrorMessages.RequiredError)]
    public SiteAlertDestination? Destination { get; set; }

    [Display(Name = "نمایش در تمام صفحات سایت")]
    public bool ShowInAllSitePages { get; set; }

    [Display(Name = "نمایش در تمام صفحات پنل کاربری")]
    public bool ShowInAllUserpanelPages { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Destination is null && !ShowInAllSitePages && !ShowInAllUserpanelPages)
            yield return new ValidationResult(string.Format(ErrorMessages.RequiredError, "محل نمایش"),[nameof(Destination)]);
    }

    [Display(Name = "متن هشدار")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MaxLength(2000, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string Text { get; set; }
}

public class AdminSiteAlertViewModel
{
    public int Id { get; set; }
    public SiteAlertType Type { get; set; }
    public SiteAlertDestination? Destination { get; set; }
    public bool ShowInAllSitePages { get; set; }
    public bool ShowInAllUserpanelPages { get; set; }
    public string Text { get; set; }
    public DateTime CreatedDate { get; set; }
    public bool IsDeleted { get; set; }
}

public class AdminFilterSiteAlertViewModel : BasePaging<AdminSiteAlertViewModel>
{
    [Display(Name = "مرتب سازی بر اساس"), FilterInput]
    public FilterOrderBy FilterOrderBy { get; set; }

    [Display(Name = "وضعیت حذف"), FilterInput]
    public DeleteStatus DeleteStatus { get; set; }
}

/// <summary>What the site needs to draw one alert.</summary>
public class ClientSiteAlertViewModel
{
    public SiteAlertType Type { get; set; }
    public string Text { get; set; }
}
