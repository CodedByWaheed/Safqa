using Microsoft.Data.SqlClient;
using SAFQA_BL.Exceptions;
using SAFQA_BL.Interface;
using SAFQA_BL.Models;
using SAFQA_DL.Interfaces;
using SAFQA_DL.Models;

namespace SAFQA_BL.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<List<CategoryModel>> GetActiveTreeAsync()
    {
        var data = await _categoryRepository.GetActiveAsync();

        var categories = data.Select(MapToModel).ToList();

        var lookup = categories.ToDictionary(x => x.CategoryId);

        var roots = new List<CategoryModel>();

        foreach (var category in categories)
        {
            if (category.ParentCategoryId.HasValue &&
                lookup.TryGetValue(category.ParentCategoryId.Value, out var parent))
            {
                parent.Children.Add(category);
            }
            else
            {
                // Also handles an active child whose parent is inactive.
                roots.Add(category);
            }
        }

        SortTree(roots);

        return roots;
    }

    public async Task<int> CreateAsync(CategoryModel category)
    {
        Validate(category);

        try
        {

            return await _categoryRepository.CreateAsync(MapToData(category));
        }
        catch (SqlException ex)
        {
            var mappedException = SqlExceptionMapper.Map(ex);

            if (mappedException is not null)
                throw mappedException;

            throw;
        }
    }

    public async Task UpdateAsync(CategoryModel category)
    {
        if (category.CategoryId <= 0)
            throw new ArgumentException("Invalid category ID.");

        Validate(category);

        try
        {

            await _categoryRepository.UpdateAsync(MapToData(category));
        }
        catch (SqlException ex)
        {
            var mappedException = SqlExceptionMapper.Map(ex);

            if (mappedException is not null)
                throw mappedException;

            throw;
        }
    }

    public async Task UpdateStatusAsync(int categoryId, bool isActive)
    {
        if (categoryId <= 0)
            throw new ArgumentException("Invalid category ID.");
        try
        {

            await _categoryRepository.UpdateStatusAsync(categoryId, isActive);
        }
        catch (SqlException ex)
        {
            var mappedException = SqlExceptionMapper.Map(ex);

            if (mappedException is not null)
                throw mappedException;

            throw;
        }
    }

    private static void Validate(CategoryModel category)
    {
        if (string.IsNullOrWhiteSpace(category.CategoryName))
            throw new ArgumentException("Category name is required.");

        if (category.CategoryName.Length > 100)
            throw new ArgumentException("Category name cannot exceed 100 characters.");

        if (category.Description?.Length > 500)
            throw new ArgumentException("Description cannot exceed 500 characters.");

        if (category.SortOrder < 0)
            throw new ArgumentException("SortOrder cannot be negative.");
    }

    private static void SortTree(List<CategoryModel> categories)
    {
        categories.Sort((a, b) =>
        {
            var sort = a.SortOrder.CompareTo(b.SortOrder);
            return sort != 0 ? sort: string.Compare(a.CategoryName, b.CategoryName,StringComparison.OrdinalIgnoreCase);
        });

        foreach (var category in categories)
            SortTree(category.Children);
    }

    private static CategoryModel MapToModel(CategoryDataModel data)
    {
        return new CategoryModel
        {
            CategoryId = data.CategoryId,
            ParentCategoryId = data.ParentCategoryId,
            CategoryName = data.CategoryName,
            Description = data.Description,
            IsActive = data.IsActive,
            SortOrder = data.SortOrder,
            CreatedAt = data.CreatedAt
        };
    }

    private static CategoryDataModel MapToData(CategoryModel model)
    {
        return new CategoryDataModel
        {
            CategoryId = model.CategoryId,
            ParentCategoryId = model.ParentCategoryId,
            CategoryName = model.CategoryName,
            Description = model.Description,
            IsActive = model.IsActive,
            SortOrder = model.SortOrder,
            CreatedAt = model.CreatedAt
        };
    }
}