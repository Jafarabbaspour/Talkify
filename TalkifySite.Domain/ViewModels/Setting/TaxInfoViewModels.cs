using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace TalkifySite.Domain.ViewModels.Setting;

/// <summary>The legal details of a party to an invoice, buyer or seller.</summary>
public class TaxDetailsViewModel
{
    [Display(Name = "شناسه ملی")]
    [MaxLength(11, ErrorMessage = "شناسه ملی بیش از 11 نویسه است.")]
    [RegularExpression(@"^[0-9۰-۹٠-٩]{10,11}$", ErrorMessage = "شناسه ملی باید ۱۰ یا ۱۱ رقم باشد.")]
    public string? NationalId { get; set; }

    [Display(Name = "کد اقتصادی")]
    [MaxLength(20, ErrorMessage = "کد اقتصادی بیش از 20 نویسه است.")]
    public string? EconomicCode { get; set; }

    [Display(Name = "شماره ثبت")]
    [MaxLength(20, ErrorMessage = "شماره ثبت بیش از 20 نویسه است.")]
    public string? RegistrationNumber { get; set; }

    [Display(Name = "نشانی")]
    [MaxLength(500, ErrorMessage = "نشانی بیش از 500 نویسه است.")]
    public string? Address { get; set; }

    [Display(Name = "کد پستی")]
    [MaxLength(10, ErrorMessage = "کد پستی بیش از 10 نویسه است.")]
    [RegularExpression(@"^[0-9۰-۹٠-٩]{10}$", ErrorMessage = "کد پستی باید ۱۰ رقم باشد.")]
    public string? PostalCode { get; set; }

    [Display(Name = "شماره مالیاتی")]
    [MaxLength(30, ErrorMessage = "شماره مالیاتی بیش از 30 نویسه است.")]
    public string? TaxNumber { get; set; }
}

public class AdminTaxInfoViewModel : TaxDetailsViewModel
{
    [Display(Name = "نام فروشنده")]
    [MaxLength(200, ErrorMessage = "نام فروشنده بیش از 200 نویسه است.")]
    public string? Name { get; set; }

    [Display(Name = "شماره تماس")]
    [MaxLength(20, ErrorMessage = "شماره تماس بیش از 20 نویسه است.")]
    public string? Phone { get; set; }

    [Display(Name = "امضای فروشنده (PNG، حداکثر ۵۰۰ کیلوبایت)")]
    public IFormFile? SignatureFile { get; set; }

    /// <summary>The saved signature as a data address, for the preview only.</summary>
    public string? SignaturePreview { get; set; }
}
