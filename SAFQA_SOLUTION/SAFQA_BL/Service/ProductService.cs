using Microsoft.Data.SqlClient;
using SAFQA_BL.Exceptions;
using SAFQA_BL.Interface;
using SAFQA_BL.Models;
using SAFQA_BL.Models.Product;
using SAFQA_DL.Interfaces;
using SAFQA_DL.Models;
using SAFQA_DL.Models.Product;

namespace SAFQA_BL.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<PagedResult<ProductModel>> GetActivePagedAsync(
        int? categoryId, string? search, int page, int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var result = await _repository.GetActivePagedAsync(
            categoryId, search, page, pageSize);

        return new PagedResult<ProductModel>
        {
            Page = page,
            PageSize = pageSize,
            TotalCount = result.TotalCount,
            Items = result.Items.Select(Map).ToList()
        };
    }

    public async Task<ProductModel?> GetActiveByIdAsync(int productId)
    {
        var product = await _repository.GetActiveByIdAsync(productId);
        return product is null ? null : Map(product);
    }

    public Task<int> CreateAsync(ProductCreateModel model)
    {
        Validate(model);
        try
        {
            return _repository.CreateAsync(new ProductCreateDataModel
            {
                CategoryId = model.CategoryId,
                UnitId = model.UnitId,
                ProductName = model.ProductName.Trim(),
                Description = model.Description,
                URL= model.URL,
                MinimumQuantity = model.MinimumQuantity,
                MinPrice = model.MinPrice,
                MaxPrice = model.MaxPrice
            });
        }catch (SqlException ex)
        {
            var mappedException = SqlExceptionMapper.Map(ex);

            if (mappedException is not null)
                throw mappedException;

            throw;
        }
    }

    public Task UpdateAsync(ProductUpdateModel model)
    {
        Validate(model);
        try
        {

            return _repository.UpdateAsync(new ProductUpdateDataModel
            {
                ProductId = model.ProductId,
                CategoryId = model.CategoryId,
                UnitId = model.UnitId,
                ProductName = model.ProductName.Trim(),
                Description = model.Description,
                URL = model.URL,
                MinimumQuantity = model.MinimumQuantity,
                MinPrice = model.MinPrice,
                MaxPrice = model.MaxPrice
            });
        }
        catch (SqlException ex)
        {
            var mappedException = SqlExceptionMapper.Map(ex);

            if (mappedException is not null)
                throw mappedException;

            throw;
        }
    }

    public Task SetImageAsync(int productId, string imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl))
            throw new ArgumentException("Image URL is required.");
        try
        {

            return _repository.SetImageAsync(productId, imageUrl);
        }
        catch (SqlException ex)
        {
            var mappedException = SqlExceptionMapper.Map(ex);

            if (mappedException is not null)
                throw mappedException;

            throw;
        }
    }

    public Task DeleteImageAsync(int productId) => _repository.DeleteImageAsync(productId);

    public Task SetStatusAsync(int productId, bool isActive) => _repository.SetStatusAsync(productId, isActive);

    private static void Validate(ProductCreateModel model)
    {
        if (model.CategoryId <= 0)
            throw new ArgumentException("CategoryId is invalid.");

        if (model.UnitId <= 0)
            throw new ArgumentException("UnitId is invalid.");

        if (string.IsNullOrWhiteSpace(model.ProductName))
            throw new ArgumentException("ProductName is required.");

        if (model.ProductName.Length > 150)
            throw new ArgumentException("ProductName max length is 150.");

        if (model.Description?.Length > 1000)
            throw new ArgumentException("Description max length is 1000.");

        if (!Uri.TryCreate(model.URL, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new ArgumentException("ImageUrl is invalid.");
        }
        if (model.MinimumQuantity <= 0)
            throw new ArgumentException("MinimumQuantity must be positive.");

        if (model.MinPrice < 0 || model.MaxPrice < 0)
            throw new ArgumentException("Prices cannot be negative.");

        if (model.MinPrice.HasValue && model.MaxPrice.HasValue && model.MinPrice > model.MaxPrice)
            throw new ArgumentException("MinPrice cannot exceed MaxPrice.");
    }

    private static ProductModel Map(ProductDataModel p) => new()
    {
        ProductId = p.ProductId,
        CategoryId = p.CategoryId,
        UnitId = p.UnitId,
        ProductName = p.ProductName,
        Description = p.Description,
        ImageUrl = p.ImageUrl,
        MinimumQuantity = p.MinimumQuantity,
        MinPrice = p.MinPrice,
        MaxPrice = p.MaxPrice,
        UnitName = p.UnitName,
        UnitSymbol = p.UnitSymbol
    };
}