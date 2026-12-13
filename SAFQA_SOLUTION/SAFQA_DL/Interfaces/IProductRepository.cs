using SAFQA_DL.Models;
using SAFQA_DL.Models.Product;

namespace SAFQA_DL.Interfaces;

public interface IProductRepository
{
    Task<(IReadOnlyList<ProductDataModel> Items, long TotalCount)>
        GetActivePagedAsync(int? categoryId, string? search, int page, int pageSize);

    Task<ProductDataModel?> GetActiveByIdAsync(int productId);

    Task<int> CreateAsync(ProductCreateDataModel model);

    Task UpdateAsync(ProductUpdateDataModel model);

    Task SetImageAsync(int productId, string imageUrl);

    Task DeleteImageAsync(int productId);

    Task SetStatusAsync(int productId, bool isActive);
}