namespace SAFQA_DL.Models;

public class SupplierContactModel
{
    public int ContactId { get; set; }
    public int SupplierId { get; set; }

    public string? ContactName { get; set; }
    public string Phone { get; set; } = string.Empty;

    public bool IsPrimary { get; set; }
    public string? Notes { get; set; }
}