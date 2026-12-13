using SAFQA_BL.Models;

namespace SAFQA_BL.Interface;

public interface ICategoryService
{
    Task<List<CategoryModel>> GetActiveTreeAsync();

    Task<int> CreateAsync(CategoryModel category);

    Task UpdateAsync(CategoryModel category);

    Task UpdateStatusAsync(int categoryId, bool isActive);
}