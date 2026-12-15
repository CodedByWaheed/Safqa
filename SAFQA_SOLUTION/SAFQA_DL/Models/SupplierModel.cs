namespace SAFQA_DL.Models;

public class SupplierModel
{
    public int SupplierId { get; set; }

    public string SupplierName { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? Notes { get; set; }

    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }

    public List<SupplierContactModel> Contacts { get; set; } = [];
}