using SAFQA_BL.Models;
using SAFQA_DL.Models;

namespace SAFQA_BL.Interface;

public interface IDeliveryAddressService
{
    Task<DeliveryAddressModel?> GetMyAddressAsync(int userId);

    Task<(DeliveryAddressModel Address, bool WasCreated)> SaveAddressAsync(
        int userId,
        DeliveryAddressRequestModel request);
}