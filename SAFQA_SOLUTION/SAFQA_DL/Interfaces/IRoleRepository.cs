using SAFQA_DL.Models;

namespace SAFQA_DL.Interfaces;

public interface IRoleRepository
{
    Task<List<RoleDataModel>> GetAllAsync();

    Task<RoleDataModel?> GetByIdAsync(int roleId);

    Task<int> CreateAsync(string roleName, string? description);

    Task<bool> UpdateAsync(
        int roleId,
        string roleName,
        string? description);

    Task AssignPermissionsAsync(
        int roleId,
        IEnumerable<int> permissionIds);
}