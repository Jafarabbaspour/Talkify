using TalkifySite.Domain.Models.Permission;
using TalkifySite.Domain.ViewModels.Admin.Permission;

namespace TalkifySite.Application.Mappers.PermissionMappings;

public static class PermissionMapper
{
    public static AdminPermissionViewModel MapToPermissionViewModel(this Permission permission) => new()
    {
        Id = permission.Id,
        DisplayName = permission.DisplayName,
        ParentId = permission.ParentId
    };
}