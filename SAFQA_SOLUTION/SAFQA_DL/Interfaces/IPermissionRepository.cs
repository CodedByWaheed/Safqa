using SAFQA_DL.Models;

namespace SAFQA_DL.Interfaces;

public interface IPermissionRepository
{
    Task<List<PermissionDataModel>> GetAllAsync();

    Task<int> CreateAsync(
        string permissionName,
        string? description);

    Task<bool> UpdateAsync(
        int permissionId,
        string permissionName,
        string? description);
}