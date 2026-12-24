using SAFQA_BL.Models;
using SAFQA_DL.Models;

namespace SAFQA_BL.Interface;

public interface ISupplierService
{
    Task<SupplierListResultModel> GetAllAsync(
        string? search,
        bool? isActive,
        int page,
        int pageSize);

    Task<SupplierModel?> GetByIdAsync(int supplierId);

    Task<int> CreateAsync(SupplierRequestModel request);

    Task UpdateAsync(int supplierId, SupplierRequestModel request);

    Task UpdateStatusAsync(int supplierId, bool isActive);

    Task<(int UserId, int SupplierId)> CreateAccountAsync(SupplierAccountCreateRequestModel request);
}