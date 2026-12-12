using TalkifySite.Application.Cache;
using TalkifySite.Application.Mappers.PermissionMappings;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Models.Role;
using TalkifySite.Domain.ViewModels.Admin.Permission;

namespace TalkifySite.Application.Services.Implementations;

public class PermissionService(
    IPermissionRepository permissionRepository,
    IUserRoleMappingRepository userRoleMappingRepository,
    IMemoryCacheService memoryCacheService) : IPermissionService
{
    public Task<bool> CheckUserPermissionAsync(int userId, string permissionName) =>
        CheckUserPermissionAsync(userId, [permissionName]);

    public async Task<bool> CheckUserPermissionAsync(int userId, IEnumerable<string> permissionNames)
    {
        var userRoleMapping = await memoryCacheService.GetOrCreateAsync(
            CacheKey.Format(CacheKeys.UserRoleMappings, userId),
            async () => await userRoleMappingRepository.GetAllAsync(c => c.UserId == userId, includes: nameof(UserRoleMapping.Role)));

        if (userRoleMapping is null || userRoleMapping.Count == 0) return false;

        var rolePermissionMappings = await memoryCacheService.GetOrCreateAsync(CacheKeys.RolePermissionMappings,
            async () => await permissionRepository.GetAllRolePermissions());

        var names = permissionNames?.ToHashSet() ?? [];

        return rolePermissionMappings.Any(p => !p.Role.IsDeleted &&
                                               names.Contains(p.Permission.UniqueName) &&
                                               userRoleMapping.Any(s => s.RoleId == p.RoleId));
    }

    public async Task<IReadOnlyList<AdminPermissionViewModel>> GetPermissionsAsync()
    {
        var permissions = await permissionRepository.GetAllAsync();
        return permissions.Select(s => s.MapToPermissionViewModel()).ToList();
    }
}