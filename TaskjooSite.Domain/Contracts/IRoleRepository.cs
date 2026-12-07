using TaskjooSite.Domain.Contracts.Generics;
using TaskjooSite.Domain.Models.Permission;
using TaskjooSite.Domain.Models.Role;

namespace TaskjooSite.Domain.Contracts;

public interface IRoleRepository : IEfRepository<Role, short>
{
    Task InsertPermissionsToRoleAsync(List<RolePermissionMapping> permissions);

    Task DeleteRolePermissionsByIdAsync(short roleId);

    Task<List<short>> GetSelectedPermission(short roleId);
}