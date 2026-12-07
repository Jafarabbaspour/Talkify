using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using TaskjooSite.Domain.Enums.PaymentGateway;
using TaskjooSite.Domain.Shared;


namespace TaskjooSite.Domain.ViewModels.PaymentGateway;

public class AdminSideUpdatePaymentGatewayViewModel
{
    public short Id { get; set; }

    [Display(Name = "عنوان")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MaxLength(150, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string Title { get; set; }

    [Display(Name = "شناسه بازرگان")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MaxLength(100, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string MerchantId { get; set; }

    [Display(Name = "شناسه ترمینال")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MaxLength(100, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string TerminalId { get; set; }

    [Display(Name = "اطلاعات")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MaxLength(700, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string AdditionalData { get; set; }

    [Display(Name = "تصویر")]
    public IFormFile? Image { get; set; }

    public string ImageName { get; set; }

    [Display(Name = "نوع")]
    public PaymentGatewayType GatewayType { get; set; }
    
    [Display(Name = "وضعیت")]
    public GatewayStatus GatewayStatus { get; set; }
}