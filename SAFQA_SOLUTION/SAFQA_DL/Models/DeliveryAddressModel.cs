namespace SAFQA_DL.Models;

public class DeliveryAddressModel
{
    public int AddressId { get; set; }
    public int UserId { get; set; }

    public string City { get; set; } = string.Empty;
    public string Area { get; set; } = string.Empty;
    public string DetailedAddress { get; set; } = string.Empty;
    public string? AddressNotes { get; set; }
}