namespace SAFQA_DL.Models;

public class PermissionDataModel
{
    public int PermissionId { get; set; }
    public string PermissionName { get; set; } = string.Empty;
    public long BitValue { get; set; }
    public string? Description { get; set; }
}