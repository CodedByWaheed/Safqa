using SAFQA_DL.Models;

namespace SAFQA_DL.Interfaces;

public interface ISupplierRepository
{
    Task<SupplierListResultModel> GetAllAsync(
        string? search,
        bool? isActive,
        int page,
        int pageSize);

    Task<SupplierModel?> GetByIdAsync(int supplierId);

    Task<int> CreateAsync(SupplierModel supplier);

    Task<bool> UpdateAsync(SupplierModel supplier);

    Task<bool> UpdateStatusAsync(int supplierId, bool isActive);

    Task<(int UserId, int SupplierId)> CreateAccountAsync(UserDataModel user,SupplierModel supplier/*,string roleName*/);
}