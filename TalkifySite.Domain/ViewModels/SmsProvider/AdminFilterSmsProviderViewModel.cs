using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Enums.Common;
using TalkifySite.Domain.ViewModels.Common;

namespace TalkifySite.Domain.ViewModels.SmsProvider;

public class AdminFilterSmsProviderViewModel:BasePaging<AdminSideSmsProviderViewModel>
{

    [Display(Name="وضعیت حذف"), FilterInput]
    public DeleteStatus DeleteStatus { get; set; }
    
    [Display(Name="عنوان "), FilterInput]

    public string Title { get; set; }

}