using SAFQA_DL.Models;

namespace SAFQA_DL.Interfaces;

public interface ICategoryRepository
{
    Task<List<CategoryDataModel>> GetActiveAsync();

    Task<int> CreateAsync(CategoryDataModel category);

    Task UpdateAsync(CategoryDataModel category);

    Task UpdateStatusAsync(int categoryId, bool isActive);
}