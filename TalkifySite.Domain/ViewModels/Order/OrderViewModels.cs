using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Enums.Wallet;
using TalkifySite.Domain.ViewModels.Common;

namespace TalkifySite.Domain.ViewModels.Order;

public class AdminOrderViewModel
{
    public int Id { get; set; }
    public string TrackingCode { get; set; } = "";
    public int UserId { get; set; }
    public string UserName { get; set; } = "";
    public string UserMobile { get; set; } = "";
    public string PlanTitle { get; set; } = "";
    public string LengthTitle { get; set; } = "";
    public decimal PlanPrice { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal FinalAmount { get; set; }
    public DiscountType DiscountType { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? ExpireDate { get; set; }
}

public class AdminFilterOrdersViewModel : BasePaging<AdminOrderViewModel>
{
    [Display(Name = "کد پیگیری"), FilterInput]
    public string? TrackingCode { get; set; }

    [Display(Name = "شناسه کاربر"), FilterInput]
    public int? UserId { get; set; }

    [Display(Name = "موبایل کاربر"), FilterInput]
    public string? Mobile { get; set; }

    [Display(Name = "از تاریخ"), FilterInput]
    public DateTime? FromDate { get; set; }

    [Display(Name = "تا تاریخ"), FilterInput]
    public DateTime? ToDate { get; set; }

    [Display(Name = "نوع تخفیف"), FilterInput]
    public DiscountType? DiscountType { get; set; }
}

public class OrderDetailViewModel : AdminOrderViewModel
{
    public DateTime StartDate { get; set; }
    public string? DiscountCodeTitle { get; set; }
    public List<OrderPaymentLineViewModel> Payments { get; set; } = [];
}

/// <summary>A wallet movement that belongs to an order: the charge from the bank and the debit for the plan.</summary>
public class OrderPaymentLineViewModel
{
    public string TrackingCode { get; set; } = "";
    public WalletTransactionType Type { get; set; }
    public WalletTransactionStatus Status { get; set; }
    public decimal Price { get; set; }
    public DateTime Date { get; set; }
    public string? Description { get; set; }
}

public class ClientOrderViewModel
{
    public int Id { get; set; }
    public string TrackingCode { get; set; } = "";
    public string PlanTitle { get; set; } = "";
    public string LengthTitle { get; set; } = "";
    public decimal PlanPrice { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal FinalAmount { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? ExpireDate { get; set; }
}

public class CheckoutQuoteViewModel
{
    public int PlanItemId { get; set; }
    public string PlanTitle { get; set; } = "";
    public string LengthTitle { get; set; } = "";
    public decimal PlanPrice { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal FinalAmount => Math.Max(0, PlanPrice - DiscountAmount);
    public string? DiscountCode { get; set; }
    public string? DiscountTitle { get; set; }
    public string? DiscountMessage { get; set; }
    public decimal WalletBalance { get; set; }
    public int CountOfUsers { get; set; }
    public int StorageMb { get; set; }
    public int MaxMeetingMinutes { get; set; }
    public bool IsExtension { get; set; }
    public DateTime? CurrentEndDate { get; set; }
}

public class SubscriptionOverviewViewModel
{
    public string PlanName { get; set; } = "رایگان";
    public bool IsFree { get; set; } = true;
    public string? LengthText { get; set; }
    public DateTime? EndDate { get; set; }
    public int Capacity { get; set; }
    public int MaxMinutes { get; set; }
    public int StorageMb { get; set; }
    public long UsedStorageBytes { get; set; }
    public int WebinarsThisMonth { get; set; }
    public decimal WalletBalance { get; set; }
    public List<ClientOrderViewModel> Orders { get; set; } = [];
}

public class PlanOfferViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public bool IsFree { get; set; }
    public bool IsRecommended { get; set; }
    public List<string> Highlights { get; set; } = [];
    public List<PlanItemOfferViewModel> Items { get; set; } = [];
}

public class PlanItemOfferViewModel
{
    public int Id { get; set; }
    public string LengthText { get; set; } = "";
    public decimal Price { get; set; }
    public int CountOfUsers { get; set; }
    public int StorageMb { get; set; }
    public int MaxMeetingMinutes { get; set; }
    public bool IsCurrent { get; set; }
}
