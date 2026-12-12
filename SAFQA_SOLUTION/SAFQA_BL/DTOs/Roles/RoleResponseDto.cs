
public record RoleResponseDto(
    int RoleId,
    string RoleName,
    bool IsStaff,
    long PermissionMask,
    string? Description);