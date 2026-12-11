using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Models.Permission;
using TalkifySite.Domain.Models.Role;
using TalkifySite.Data.Repositories.Generics;
using Microsoft.EntityFrameworkCore;
using TalkifySite.Data.Context;

namespace TalkifySite.Data.Repositories;

public class RoleRepository(TalkifySiteDbContext context) : EfRepository<Role, short>(context), IRoleRepository
{
    public async Task InsertPermissionsToRoleAsync(List<RolePermissionMapping> permissions) =>
        await context.RolePermissionMappings.AddRangeAsync(permissions);

    public async Task DeleteRolePermissionsByIdAsync(short roleId) =>
        await context.RolePermissionMappings.Where(s => s.RoleId == roleId).ExecuteDeleteAsync();

    public async Task<List<short>> GetSelectedPermission(short roleId) =>
        await context.RolePermissionMappings.Where(s => s.RoleId == roleId)
            .Select(s => s.PermissionId).ToListAsync();
}