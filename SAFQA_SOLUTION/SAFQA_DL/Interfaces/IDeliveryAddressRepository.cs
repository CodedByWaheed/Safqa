using SAFQA_DL.Models;

namespace SAFQA_DL.Interfaces;

public interface IDeliveryAddressRepository
{
    Task<DeliveryAddressModel?> GetByUserIdAsync(int userId);

    Task<(DeliveryAddressModel Address, bool WasCreated)> UpsertAsync(
        int userId,
        DeliveryAddressModel address);
}