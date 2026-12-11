using System.ComponentModel.DataAnnotations;
using TalkifySite;
using TalkifySite.Domain.Enums.Common;
using TalkifySite.Domain.ViewModels.Common;


namespace TalkifySite.Domain.ViewModels.PaymentGateway;

public class AdminSideFilterPaymentGatewayViewModel:BasePaging<AdminSidePaymentGatewayViewModel>
{
    [Display(Name = "عنوان"),FilterInput]
    public string? Title { get; set; }

    [Display(Name = "وضعیت حذف"),FilterInput]
    public DeleteStatus DeleteStatus { get; set; }
}