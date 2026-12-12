namespace SAFQA_DL.Models;

public class RoleDataModel
{
    public int RoleId { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public bool IsStaff { get; set; }
    public long PermissionMask { get; set; }
    public string? Description { get; set; }

    public List<PermissionDataModel> Permissions { get; set; } = [];
}