using Microsoft.Data.SqlClient;
using SAFQA_BL.Exceptions;
using SAFQA_BL.Interface;
using SAFQA_BL.Models;
using SAFQA_DL.Interfaces;
using SAFQA_DL.Models;

namespace SAFQA_BL.Services;

public class PermissionService : IPermissionService
{
    private readonly IPermissionRepository _permissionRepository;

    public PermissionService(IPermissionRepository permissionRepository)
    {
        _permissionRepository = permissionRepository;
    }

    public async Task<List<PermissionDataModel>> GetAllAsync()
    {
        var permissions = await _permissionRepository.GetAllAsync();

        return permissions.Select(p => new PermissionDataModel
        {
            PermissionId = p.PermissionId,
            PermissionName = p.PermissionName,
            BitValue = p.BitValue,
            Description = p.Description
        }).ToList();
    }

    public async Task<int> CreateAsync(
        string permissionName,
        string? description)
    {
        Validate(permissionName, description);
        try
        {

            return await _permissionRepository.CreateAsync(permissionName.Trim(),description?.Trim());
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
        int permissionId,
        string permissionName,
        string? description)
    {
        if (permissionId <= 0)
            throw new ArgumentException("Invalid permission ID.");

        Validate(permissionName, description);
        try
        {

            var updated = await _permissionRepository.UpdateAsync(
                permissionId,
                permissionName.Trim(),
                description?.Trim());
        if (!updated)
            throw new KeyNotFoundException("Permission not found.");
        }
        catch (SqlException ex)
        {
            var mappedException = SqlExceptionMapper.Map(ex);

            if (mappedException is not null)
                throw mappedException;

            throw;
        }

    }

    private static void Validate(
        string permissionName,
        string? description)
    {
        if (string.IsNullOrWhiteSpace(permissionName))
            throw new ArgumentException("Permission name is required.");

        if (permissionName.Trim().Length > 100)
            throw new ArgumentException(
                "Permission name cannot exceed 100 characters.");

        if (description?.Length > 300)
            throw new ArgumentException(
                "Description cannot exceed 300 characters.");
    }
}