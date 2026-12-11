
using TalkifySite.Domain.Models.Common;
using TalkifySite.Domain.Models.Permission;

namespace TalkifySite.Domain.Models.Role;

public sealed class Role : BaseEntity<short>
{
    #region Properties

    public string Name { get; set; }

    #endregion

    #region Relations

    public ICollection<RolePermissionMapping> RolePermissionMappings { get; set; }
    public ICollection<UserRoleMapping> UserRoleMappings { get; set; }

    #endregion
}