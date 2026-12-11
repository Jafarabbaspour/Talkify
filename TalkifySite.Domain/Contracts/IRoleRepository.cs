using TalkifySite.Domain.Contracts.Generics;
using TalkifySite.Domain.Models.Permission;
using TalkifySite.Domain.Models.Role;

namespace TalkifySite.Domain.Contracts;

public interface IRoleRepository : IEfRepository<Role, short>
{
    Task InsertPermissionsToRoleAsync(List<RolePermissionMapping> permissions);

    Task DeleteRolePermissionsByIdAsync(short roleId);

    Task<List<short>> GetSelectedPermission(short roleId);
}