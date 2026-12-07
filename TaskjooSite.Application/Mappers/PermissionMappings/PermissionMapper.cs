using TaskjooSite.Domain.Models.Permission;
using TaskjooSite.Domain.ViewModels.Admin.Permission;

namespace TaskjooSite.Application.Mappers.PermissionMappings;

public static class PermissionMapper
{
    public static AdminPermissionViewModel MapToPermissionViewModel(this Permission permission) => new()
    {
        Id = permission.Id,
        DisplayName = permission.DisplayName,
        ParentId = permission.ParentId
    };
}