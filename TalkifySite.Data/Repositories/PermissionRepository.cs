using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Models.Permission;
using TalkifySite.Data.Repositories.Generics;
using Microsoft.EntityFrameworkCore;
using TalkifySite.Data.Context;

namespace TalkifySite.Data.Repositories;

public class PermissionRepository(TalkifySiteDbContext context) : EfRepository<Permission, short>(context), IPermissionRepository
{
    public async Task<List<RolePermissionMapping>> GetAllRolePermissions() => 
        await context.RolePermissionMappings
            .Include(s => s.Permission)
            .Include(c => c.Role)
            .ToListAsync();
}