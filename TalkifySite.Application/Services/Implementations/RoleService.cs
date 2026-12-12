using Microsoft.EntityFrameworkCore;
using TalkifySite.Application.Cache;
using TalkifySite.Application.Extensions;
using TalkifySite.Application.Mappers.RoleMappings;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Enums.Common;
using TalkifySite.Domain.Models.Permission;
using TalkifySite.Domain.Models.Role;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Admin.Role;

namespace TalkifySite.Application.Services.Implementations;

public class RoleService(
    IRoleRepository roleRepository,
    IUserRoleMappingRepository userRoleMappingRepository,
    IMemoryCacheService memoryCacheService,
    IUserRepository userRepository) : IRoleService
{
    private const short AdminRoleId = 1;

    public async Task<AdminFilterRolesViewModel> FilterAsync(AdminFilterRolesViewModel filter)
    {
        filter ??= new();

        var conditions = Filter.GenerateConditions<Role>();

        #region Filter

        if (!string.IsNullOrEmpty(filter.Name))
            conditions.Add(c => EF.Functions.Like(c.Name, $"%{filter.Name.Trim()}%"));

        switch (filter.DeleteStatus)
        {
            case DeleteStatus.NotDeleted:
                conditions.Add(c => !c.IsDeleted);
                break;
            case DeleteStatus.All:
                break;
            case DeleteStatus.Deleted:
                conditions.Add(c => c.IsDeleted);
                break;
        }

        #endregion

        await roleRepository.FilterAsync(filter, conditions, c => c.MapToRoleViewModel());
        return filter;
    }

    public async Task<Result> CreateAsync(AdminCreateRoleViewModel model)
    {
        var role = model.MapToRole();

        await roleRepository.InsertAsync(role);
        await roleRepository.SaveChangesAsync();

        await memoryCacheService.RemoveAsync(CacheKeys.RolePermissionMappings);

        return Result.Success(SuccessMessages.SuccessfullyDone);
    }

    public async Task<Result> UpdateAsync(AdminUpdateRoleViewModel model)
    {
        if (model.Id < 2)
            return Result.Failure(ErrorMessages.OperationFailedError);

        var role = await roleRepository.GetByIdAsync(model.Id);

        if (role is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        model.MapToRole(role);

        roleRepository.Update(role);
        await roleRepository.SaveChangesAsync();

        await memoryCacheService.RemoveAsync(CacheKeys.RolePermissionMappings);

        return Result.Success(SuccessMessages.SuccessfullyDone);
    }

    public async Task<Result<AdminUpdateRoleViewModel>> FillModelForUpdateAsync(short id)
    {
        if (id < 1)
            return Result.Failure<AdminUpdateRoleViewModel>(ErrorMessages.OperationFailedError);

        var role = await roleRepository.GetByIdAsync(id);

        if (role is null)
            return Result.Failure<AdminUpdateRoleViewModel>(ErrorMessages.NotFoundError);

        var model = role.MapToUpdateRoleViewModel();

        return model;
    }

    public async Task<Result> DeleteOrRecoverAsync(short id)
    {
        if (id < 2)
            return Result.Failure(ErrorMessages.OperationFailedError);

        var role = await roleRepository.GetByIdAsync(id);

        if (role is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        roleRepository.SoftDeleteOrRecover(role);
        await roleRepository.SaveChangesAsync();

        await memoryCacheService.RemoveAsync(CacheKeys.RolePermissionMappings);

        return Result.Success(SuccessMessages.SuccessfullyDone);
    }

    private Task<bool> IsFullAdminAsync(int userId) =>
        userRoleMappingRepository.AnyAsync(m => m.UserId == userId && m.RoleId == AdminRoleId && !m.Role.IsDeleted);

    private async Task<HashSet<short>> GetPermissionIdsOfRolesAsync(IEnumerable<short> roleIds)
    {
        var permissions = new HashSet<short>();
        foreach (var roleId in roleIds)
            permissions.UnionWith(await roleRepository.GetSelectedPermission(roleId));

        return permissions;
    }

    private async Task<List<short>> GetActiveRoleIdsAsync(int userId) =>
        await userRoleMappingRepository.GetAllAsync(s => s.RoleId, s => s.UserId == userId && !s.Role.IsDeleted);

    private async Task<HashSet<short>> GetPermissionIdsOfUserAsync(int userId) =>
        await GetPermissionIdsOfRolesAsync(await GetActiveRoleIdsAsync(userId));

    public async Task<bool> CanManageUserAsync(int actorId, int targetUserId) =>
        await IsFullAdminAsync(actorId) || !await IsFullAdminAsync(targetUserId);

    public async Task<Result> SetPermissionToRoleAsync(AdminSetPermissionToRoleViewModel model, int actorId)
    {
        if (model.RoleId < 2)
            return Result.Failure(ErrorMessages.OperationFailedError);

        // nobody hands out a permission they do not hold themself
        if (!await IsFullAdminAsync(actorId))
        {
            var current = await roleRepository.GetSelectedPermission(model.RoleId);
            var added = model.PermissionIds?.Select(id => (short)id).Except(current).ToList() ?? [];
            if (!added.All((await GetPermissionIdsOfUserAsync(actorId)).Contains))
                return Result.Failure(ErrorMessages.CannotGrantMoreThanOwnError);
        }

        await roleRepository.DeleteRolePermissionsByIdAsync(model.RoleId);
        var rolePermission = new List<RolePermissionMapping>();

        if (model.PermissionIds is not null && model.PermissionIds?.Count > 0)
        {
            foreach (var permissionId in model.PermissionIds)
            {
                rolePermission.Add(new(roleId: model.RoleId, permissionId: permissionId));
            }

            await roleRepository.InsertPermissionsToRoleAsync(rolePermission);
        }

        await roleRepository.SaveChangesAsync();

        await memoryCacheService.RemoveAsync(CacheKeys.RolePermissionMappings);

        return Result.Success(SuccessMessages.SavedChangesSuccessfully);
    }

    public async Task<List<short>> GetRoleSelectedPermissionAsync(short roleId) =>
        await roleRepository.GetSelectedPermission(roleId);

    public async Task<bool> IsUserAdminAsync(int userId) =>
        await roleRepository.AnyAsync(s => !s.IsDeleted && s.UserRoleMappings.Any(item => item.UserId == userId));

    public async Task<string> GetRoleIdsJoinByCommaAsync(int userId)
    {
        if (userId < 1) return string.Empty;

        var roleIds = await userRoleMappingRepository.GetAllAsync(s => s.RoleId, s => s.UserId == userId && !s.Role.IsDeleted);

        if (roleIds is null) return string.Empty;

        return string.Join(",", roleIds);
    }

    public async Task<Result> SetRoleToUserAsync(AdminSetRoleToUserViewModel model, int actorId)
    {
        if (model.UserId < 1) return Result.Failure(ErrorMessages.SomethingWentWrong);

        var user = await userRepository.GetByIdAsync(model.UserId);

        if (user is null) return Result.Failure(ErrorMessages.UserNotFoundError);

        var roleIds = model.RoleIds?.ConvertStringToShortList();

        // only a full admin gives or takes the full admin role; others give only what they hold
        if (!await IsFullAdminAsync(actorId))
        {
            if (roleIds?.Contains(AdminRoleId) == true || await IsFullAdminAsync(model.UserId))
                return Result.Failure(ErrorMessages.CannotGrantMoreThanOwnError);

            var added = roleIds?.Except(await GetActiveRoleIdsAsync(model.UserId)).ToList() ?? [];
            var addedPermissions = await GetPermissionIdsOfRolesAsync(added);
            if (!addedPermissions.IsSubsetOf(await GetPermissionIdsOfUserAsync(actorId)))
                return Result.Failure(ErrorMessages.CannotGrantMoreThanOwnError);
        }

        // without one admin left nobody could give roles again
        if (roleIds?.Contains(AdminRoleId) != true)
        {
            var adminIds = await userRoleMappingRepository.GetAllAsync(s => s.UserId,
                s => s.RoleId == AdminRoleId && !s.User.IsDeleted);

            if (adminIds.Count == 1 && adminIds.Contains(model.UserId))
                return Result.Failure("این کاربر تنها مدیر سایت است و نقش ادمین او حذف نمی‌شود.");
        }

        await userRoleMappingRepository.ExecuteDeleteRange(s => s.UserId == model.UserId);

        if (roleIds is not null && roleIds.Any())
        {
            var userRoleMappings = roleIds.Select(s => new UserRoleMapping
            {
                UserId = model.UserId,
                RoleId = s
            }).ToList();
            
            await userRoleMappingRepository.InsertRangeAsync(userRoleMappings);
            await userRoleMappingRepository.SaveChangesAsync();
        }

        await memoryCacheService.RemoveAsync(CacheKey.Format(CacheKeys.UserRoleMappings, user.Id));
        
        return Result.Success(SuccessMessages.SuccessfullyDone);
    }
}