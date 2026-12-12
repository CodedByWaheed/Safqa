
namespace SAFQA_BL.DTOs.Permissions;

public record CreatePermissionRequestDto(
    string PermissionName,
    string? Description);