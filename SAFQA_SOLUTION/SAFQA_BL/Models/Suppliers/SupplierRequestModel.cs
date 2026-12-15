namespace SAFQA_BL.Models;

public class SupplierRequestModel
{
    public string SupplierName { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? Notes { get; set; }

    public List<SupplierContactRequestModel> Contacts { get; set; } = [];
}