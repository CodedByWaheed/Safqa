using SAFQA_BL.Models;
using SAFQA_DL.Models;  

namespace SAFQA_BL.Interface;

public interface IPermissionService
{
    Task<List<PermissionDataModel>> GetAllAsync();

    Task<int> CreateAsync(
        string permissionName,
        string? description);

    Task UpdateAsync(
        int permissionId,
        string permissionName,
        string? description);
}