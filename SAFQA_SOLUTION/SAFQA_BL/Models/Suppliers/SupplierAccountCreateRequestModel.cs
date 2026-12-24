namespace SAFQA_BL.Models;

public class SupplierAccountCreateRequestModel
{
    // User
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? Phone { get; set; }

    // Supplier
    public string SupplierName { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? Notes { get; set; }

    public List<SupplierContactRequestModel> Contacts { get; set; } = [];
}