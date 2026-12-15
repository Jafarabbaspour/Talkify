using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.ViewModels.Common;

namespace TalkifySite.Domain.ViewModels.Order;

public enum OfficialInvoiceStatus
{
    [Display(Name = "در انتظار صدور")] Waiting,
    [Display(Name = "صادر شده")] Ready,
    [Display(Name = "دریافت شده")] Downloaded
}

/// <summary>What the orders list shows about one order: either the request, or what requesting would cost.</summary>
public class OrderOfficialInvoice
{
    public int? RequestId { get; set; }
    public OfficialInvoiceStatus Status { get; set; }
    public decimal Fee { get; set; }
    public decimal TaxPercent { get; set; }
    /// <summary>What the account knows of the buyer, for the modal's form.</summary>
    public TalkifySite.Domain.ViewModels.Setting.TaxDetailsViewModel Buyer { get; set; } = new();
}

public class OfficialInvoiceQuoteViewModel
{
    public ClientOrderViewModel Order { get; set; } = null!;
    public decimal TaxPercent { get; set; }
    public decimal Fee { get; set; }
    public decimal WalletBalance { get; set; }
}

public class AdminOfficialInvoiceViewModel
{
    public int Id { get; set; }
    public int? Number { get; set; }
    public int OrderId { get; set; }
    public string TrackingCode { get; set; } = "";
    public string UserName { get; set; } = "";
    public string UserMobile { get; set; } = "";
    public string PlanTitle { get; set; } = "";
    public decimal Amount { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? GeneratedDate { get; set; }
    public DateTime? DownloadedDate { get; set; }
}

public class AdminFilterOfficialInvoiceViewModel : BasePaging<AdminOfficialInvoiceViewModel>
{
    [Display(Name = "موبایل کاربر"), FilterInput]
    public string? Mobile { get; set; }

    [Display(Name = "وضعیت"), FilterInput]
    public OfficialInvoiceStatus? Status { get; set; }

    [FilterInput]
    public int? RequestId { get; set; }
}
