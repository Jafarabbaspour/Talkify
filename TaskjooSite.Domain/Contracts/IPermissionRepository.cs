using TaskjooSite.Domain.Contracts.Generics;
using TaskjooSite.Domain.Models.Permission;

namespace TaskjooSite.Domain.Contracts;

public interface IPermissionRepository : IEfRepository<Permission, short>
{
    Task<List<RolePermissionMapping>> GetAllRolePermissions();
}