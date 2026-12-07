using TaskjooSite.Domain.Contracts;
using TaskjooSite.Domain.Models.Permission;
using TaskjooSite.Domain.Models.Role;
using TaskjooSite.Data.Repositories.Generics;
using Microsoft.EntityFrameworkCore;
using TaskjooSite.Data.Context;

namespace TaskjooSite.Data.Repositories;

public class RoleRepository(TaskjooSiteDbContext context) : EfRepository<Role, short>(context), IRoleRepository
{
    public async Task InsertPermissionsToRoleAsync(List<RolePermissionMapping> permissions) =>
        await context.RolePermissionMappings.AddRangeAsync(permissions);

    public async Task DeleteRolePermissionsByIdAsync(short roleId) =>
        await context.RolePermissionMappings.Where(s => s.RoleId == roleId).ExecuteDeleteAsync();

    public async Task<List<short>> GetSelectedPermission(short roleId) =>
        await context.RolePermissionMappings.Where(s => s.RoleId == roleId)
            .Select(s => s.PermissionId).ToListAsync();
}