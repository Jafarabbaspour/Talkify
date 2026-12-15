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
    public decimal TaxPercent { get; set; }
    public decimal TaxAmount { get; set; }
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
    public OrderOfficialInvoice? OfficialInvoice { get; set; }

    /// <summary>VAT paid afterwards, with the official invoice request; 0 when it was paid at checkout.</summary>
    public decimal TaxPaidLater => OfficialInvoice is { RequestId: not null } request ? request.Fee : 0;
    public int Id { get; set; }
    public string TrackingCode { get; set; } = "";
    public string PlanTitle { get; set; } = "";
    public string LengthTitle { get; set; } = "";
    public decimal PlanPrice { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TaxPercent { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal FinalAmount { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? ExpireDate { get; set; }
}

/// <summary>VAT on the price after discount, in whole tomans.</summary>
public static class Vat
{
    public static decimal Of(decimal amount, decimal percent) => Math.Round(amount * percent / 100, 0, MidpointRounding.AwayFromZero);
}

public class CheckoutQuoteViewModel
{
    /// <summary>What the account already knows of the buyer, for the official invoice form.</summary>
    public TalkifySite.Domain.ViewModels.Setting.TaxDetailsViewModel Buyer { get; set; } = new();
    public bool IsPass { get; set; }
    public int MaxCameras { get; set; }
    public int PlanItemId { get; set; }
    public string PlanTitle { get; set; } = "";
    public string LengthTitle { get; set; } = "";
    public decimal PlanPrice { get; set; }
    public decimal DiscountAmount { get; set; }
    /// <summary>The percent from the site settings; 0 means VAT is not offered.</summary>
    public decimal TaxPercent { get; set; }
    public bool IsTaxed { get; set; }
    /// <summary>What the discount is worth as a percent of the plan price (fixed amounts too).</summary>
    public int DiscountPercent => PlanPrice > 0 ? (int)Math.Round(DiscountAmount / PlanPrice * 100) : 0;
    public decimal NetAmount => Math.Max(0, PlanPrice - DiscountAmount);
    public decimal TaxAmount => IsTaxed ? Vat.Of(NetAmount, TaxPercent) : 0;
    public decimal FinalAmount => NetAmount + TaxAmount;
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
    public int MaxCameras { get; set; }
    public List<Meeting.WebinarPass> Passes { get; set; } = [];
    public int MaxMinutes { get; set; }
    public int StorageMb { get; set; }
    public long UsedStorageBytes { get; set; }
    public int WebinarsThisMonth { get; set; }
    public decimal WalletBalance { get; set; }
    public List<ClientOrderViewModel> Orders { get; set; } = [];
}


