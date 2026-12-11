using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Enums.Common;
using TalkifySite.Domain.ViewModels.Common;

namespace TalkifySite.Domain.ViewModels.Admin.Role;

public class AdminFilterRolesViewModel : BasePaging<AdminRoleViewModel>
{
    [Display(Name = "عنوان")]
    [FilterInput]
    public string? Name { get; set; }

    [Display(Name = "وضعیت حذف")]
    [FilterInput]
    public DeleteStatus DeleteStatus { get; set; }
}