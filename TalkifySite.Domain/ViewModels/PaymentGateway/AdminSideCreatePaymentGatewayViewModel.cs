using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using TalkifySite.Domain.Enums.PaymentGateway;
using TalkifySite.Domain.Shared;


namespace TalkifySite.Domain.ViewModels.PaymentGateway;

public class AdminSideCreatePaymentGatewayViewModel
{
    [Display(Name = "عنوان")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MaxLength(150, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string Title { get; set; }

    [Display(Name = "Merchant Id")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MaxLength(100, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string MerchantId { get; set; }

    [Display(Name = "Terminal Id")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MaxLength(100, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string TerminalId { get; set; }

    [Display(Name = "اطلاعات")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    [MaxLength(700, ErrorMessage = ErrorMessages.MaxLengthError)]
    public string AdditionalData { get; set; }

    [Display(Name = "تصویر")]
    [Required(ErrorMessage = ErrorMessages.RequiredError)]
    public IFormFile Image { get; set; }

    [Display(Name = "نوع")]
    public PaymentGatewayType GatewayType { get; set; }
    
    [Display(Name = "وضعیت")]
    public GatewayStatus GatewayStatus { get; set; }
}

public class PaymentGatewayInfoViewModel
{
    public string Title { get; set; }
    public string? Image { get; set; }
    public short Id { get; set; }

    [Display(Name = "نوع")]
    public PaymentGatewayType GatewayType { get; set; }
    
    [Display(Name = "وضعیت")]
    public GatewayStatus GatewayStatus { get; set; }
}