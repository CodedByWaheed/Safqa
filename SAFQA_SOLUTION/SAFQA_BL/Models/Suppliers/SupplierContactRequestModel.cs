namespace SAFQA_BL.Models;

public class SupplierContactRequestModel
{
    public string? ContactName { get; set; }
    public string Phone { get; set; } = string.Empty;
    public bool IsPrimary { get; set; }
    public string? Notes { get; set; }
}