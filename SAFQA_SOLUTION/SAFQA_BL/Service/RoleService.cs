using Microsoft.Data.SqlClient;
using SAFQA_BL.Exceptions;
using SAFQA_BL.Interface;
using SAFQA_BL.Models;
using SAFQA_DL.Interfaces;
using SAFQA_DL.Models;

namespace SAFQA_BL.Services;

public class RoleService : IRoleService
{
    private readonly IRoleRepository _roleRepository;

    public RoleService(IRoleRepository roleRepository)
    {
        _roleRepository = roleRepository;
    }

    public async Task<List<RoleModel>> GetAllAsync()
    {
        var roles = await _roleRepository.GetAllAsync();

        return roles.Select(MapToModel).ToList();
    }

    public async Task<RoleModel?> GetByIdAsync(int roleId)
    {
        if (roleId <= 0)
            throw new ArgumentException("Invalid role ID.");

        var role = await _roleRepository.GetByIdAsync(roleId);

        return role is null ? null : MapToModel(role);
    }

    public async Task<int> CreateAsync(
        string roleName,
        string? description)
    {
        ValidateName(roleName, 100);
        ValidateDescription(description);
        try
        {

            return await _roleRepository.CreateAsync(roleName.Trim(),description?.Trim());
        }
        catch (SqlException ex)
        {
            var mappedException = SqlExceptionMapper.Map(ex);

            if (mappedException is not null)
                throw mappedException;

            throw;
        }
    }

    public async Task UpdateAsync(
        int roleId,
        string roleName,
        string? description)
    {
        if (roleId <= 0)
            throw new ArgumentException("Invalid role ID.");

        ValidateName(roleName, 100);
        ValidateDescription(description);
        try
        {

            var updated = await _roleRepository.UpdateAsync(roleId,roleName.Trim(),description?.Trim());
            if (!updated)
                throw new KeyNotFoundException("Role not found.");
        }
        catch (SqlException ex)
        {
            var mappedException = SqlExceptionMapper.Map(ex);

            if (mappedException is not null)
                throw mappedException;

            throw;
        }

       
    }

    public async Task AssignPermissionsAsync(int roleId,IEnumerable<int> permissionIds)
    {
        if (roleId <= 0)
            throw new ArgumentException("Invalid role ID.");

        var ids = permissionIds?.ToList()?? throw new ArgumentNullException(nameof(permissionIds));

        if (ids.Any(id => id <= 0)) throw new ArgumentException("Invalid permission ID.");

        if (ids.Distinct().Count() != ids.Count) throw new ArgumentException("Duplicate permission IDs.");
        try
        {

            await _roleRepository.AssignPermissionsAsync(roleId, ids);
        }
        catch (SqlException ex)
        {
            var mappedException = SqlExceptionMapper.Map(ex);

            if (mappedException is not null)
                throw mappedException;

            throw;
        }
    }

    private static RoleModel MapToModel(RoleDataModel data)
    {
        return new RoleModel
        {
            RoleId = data.RoleId,
            RoleName = data.RoleName,
            IsStaff = data.IsStaff,
            PermissionMask = data.PermissionMask,
            Description = data.Description,
            Permissions = data.Permissions
                .Select(p => new PermissionModel
                {
                    PermissionId = p.PermissionId,
                    PermissionName = p.PermissionName,
                    BitValue = p.BitValue,
                    Description = p.Description
                })
                .ToList()
        };
    }

    private static void ValidateName(string name, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.");

        if (name.Trim().Length > maxLength)
            throw new ArgumentException(
                $"Name cannot exceed {maxLength} characters.");
    }

    private static void ValidateDescription(string? description)
    {
        if (description?.Length > 300)
            throw new ArgumentException(
                "Description cannot exceed 300 characters.");
    }
}