using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Admin.Role;

namespace TalkifySite.Application.Services.Interfaces;

public interface IRoleService
{
    #region Role

    Task<AdminFilterRolesViewModel> FilterAsync(AdminFilterRolesViewModel filter);

    Task<Result<AdminUpdateRoleViewModel>> FillModelForUpdateAsync(short id);
    
    Task<string> GetRoleIdsJoinByCommaAsync(int userId);

    Task<Result> CreateAsync(AdminCreateRoleViewModel model);

    Task<Result> UpdateAsync(AdminUpdateRoleViewModel model);

    Task<Result> DeleteOrRecoverAsync(short id);

    #endregion

    #region RolePermission

    Task<Result> SetPermissionToRoleAsync(AdminSetPermissionToRoleViewModel model, int actorId);

    Task<List<short>> GetRoleSelectedPermissionAsync(short roleId);

    #endregion

    #region UserRole

    Task<bool> IsUserAdminAsync(int userId);

    Task<Result> SetRoleToUserAsync(AdminSetRoleToUserViewModel model, int actorId);

    /// <summary>Only a full admin may edit or delete a full admin.</summary>
    Task<bool> CanManageUserAsync(int actorId, int targetUserId);
    
    #endregion
}