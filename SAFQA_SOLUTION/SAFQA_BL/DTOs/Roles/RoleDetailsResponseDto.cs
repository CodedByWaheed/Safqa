using SAFQA_BL.DTOs;


public record RoleDetailsResponseDto(
    int RoleId,
    string RoleName,
    bool IsStaff,
    long PermissionMask,
    string? Description,
    List<PermissionResponseDto> Permissions);