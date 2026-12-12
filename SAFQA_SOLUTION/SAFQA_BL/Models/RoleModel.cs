using SAFQA_DL.Models;

namespace SAFQA_BL.Models;

public class RoleModel
{
    public int RoleId { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public bool IsStaff { get; set; }
    public long PermissionMask { get; set; }
    public string? Description { get; set; }

    public List<PermissionModel> Permissions { get; set; } = [];
}