using TalkifySite.Domain.Contracts.Generics;
using TalkifySite.Domain.Models.Permission;

namespace TalkifySite.Domain.Contracts;

public interface IPermissionRepository : IEfRepository<Permission, short>
{
    Task<List<RolePermissionMapping>> GetAllRolePermissions();
}