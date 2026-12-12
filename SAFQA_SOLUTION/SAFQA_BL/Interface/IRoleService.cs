using SAFQA_BL.Models;

namespace SAFQA_BL.Interface;

public interface IRoleService
{
    Task<List<RoleModel>> GetAllAsync();

    Task<RoleModel?> GetByIdAsync(int roleId);

    Task<int> CreateAsync(string roleName, string? description);

    Task UpdateAsync(
        int roleId,
        string roleName,
        string? description);

    Task AssignPermissionsAsync(
        int roleId,
        IEnumerable<int> permissionIds);
}