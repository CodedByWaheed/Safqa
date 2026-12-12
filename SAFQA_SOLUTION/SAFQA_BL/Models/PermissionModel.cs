namespace SAFQA_BL.Models;

public class PermissionModel
{
    public int PermissionId { get; set; }
    public string PermissionName { get; set; } = string.Empty;
    public long BitValue { get; set; }
    public string? Description { get; set; }
}