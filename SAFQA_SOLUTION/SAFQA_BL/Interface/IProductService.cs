using SAFQA_BL.Models;
using SAFQA_BL.Models.Product;

namespace SAFQA_BL.Interface;

public interface IProductService
{
    Task<PagedResult<ProductModel>> GetActivePagedAsync(
        int? categoryId, string? search, int page, int pageSize);

    Task<ProductModel?> GetActiveByIdAsync(int productId);

    Task<int> CreateAsync(ProductCreateModel model);

    Task UpdateAsync(ProductUpdateModel model);

    Task SetImageAsync(int productId, string imageUrl);

    Task DeleteImageAsync(int productId);

    Task SetStatusAsync(int productId, bool isActive);
}