using TaskjooSite.Domain.Contracts;
using TaskjooSite.Domain.Models.Permission;
using TaskjooSite.Data.Repositories.Generics;
using Microsoft.EntityFrameworkCore;
using TaskjooSite.Data.Context;

namespace TaskjooSite.Data.Repositories;

public class PermissionRepository(TaskjooSiteDbContext context) : EfRepository<Permission, short>(context), IPermissionRepository
{
    public async Task<List<RolePermissionMapping>> GetAllRolePermissions() => 
        await context.RolePermissionMappings
            .Include(s => s.Permission)
            .Include(c => c.Role)
            .ToListAsync();
}