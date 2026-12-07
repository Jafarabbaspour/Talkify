using System.ComponentModel.DataAnnotations;
using TaskjooSite;
using TaskjooSite.Domain.Enums.Common;
using TaskjooSite.Domain.ViewModels.Common;


namespace TaskjooSite.Domain.ViewModels.PaymentGateway;

public class AdminSideFilterPaymentGatewayViewModel:BasePaging<AdminSidePaymentGatewayViewModel>
{
    [Display(Name = "عنوان"),FilterInput]
    public string? Title { get; set; }

    [Display(Name = "وضعیت حذف"),FilterInput]
    public DeleteStatus DeleteStatus { get; set; }
}