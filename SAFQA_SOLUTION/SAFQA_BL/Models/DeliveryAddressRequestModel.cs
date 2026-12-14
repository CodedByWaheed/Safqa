namespace SAFQA_BL.Models;

public class DeliveryAddressRequestModel
{
    public string City { get; set; } = string.Empty;
    public string Area { get; set; } = string.Empty;
    public string DetailedAddress { get; set; } = string.Empty;
    public string? AddressNotes { get; set; }
}