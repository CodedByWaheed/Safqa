using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAFQA_BL.DTOs;
using SAFQA_BL.Interface;
using SAFQA_BL.Models;

namespace SAFQA_API.Controllers;

[ApiController]
[Route("api/Categories")]
[Authorize]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    // Public active nested category tree
    [HttpGet("categories")]
    [AllowAnonymous]
    public async Task<IActionResult> GetActiveCategories()
    {
        var categories = await _categoryService.GetActiveTreeAsync();

        return Ok(categories.Select(MapToResponse));
    }

    // Create category
    [HttpPost("admin/categories")]
    //[Authorize(Policy = "ManageCategories")]
    public async Task<IActionResult> Create(
        [FromBody] CreateCategoryRequest request)
    {
        var model = new CategoryModel
        {
            ParentCategoryId = request.ParentCategoryId == 0 ? null : request.ParentCategoryId,
            CategoryName = request.CategoryName,
            Description = request.Description,
            SortOrder = request.SortOrder
        };

        var categoryId = await _categoryService.CreateAsync(model);

        return StatusCode(StatusCodes.Status201Created,
            new { categoryId });
    }

    // Update category details
    [HttpPut("admin/categories/{categoryId:int}")]
   // [Authorize(Policy = "ManageCategories")]
    public async Task<IActionResult> Update(
        int categoryId,
        [FromBody] UpdateCategoryRequest request)
    {
        var model = new CategoryModel
        {
            CategoryId = categoryId,
            ParentCategoryId = request.ParentCategoryId == 0 ? null : request.ParentCategoryId,
            CategoryName = request.CategoryName,
            Description = request.Description,
            SortOrder = request.SortOrder
        };

        await _categoryService.UpdateAsync(model);

        return NoContent();
    }

    // Activate / deactivate
    [HttpPut("admin/categories/{categoryId:int}/status")]
    //[Authorize(Policy = "ManageCategories")]
    public async Task<IActionResult> UpdateStatus(
        int categoryId,
        [FromBody] UpdateCategoryStatusRequest request)
    {
        await _categoryService.UpdateStatusAsync(
            categoryId,
            request.IsActive);

        return NoContent();
    }

    private static CategoryResponse MapToResponse(CategoryModel model)
    {
        return new CategoryResponse
        {
            CategoryId = model.CategoryId,
            ParentCategoryId = model.ParentCategoryId,
            CategoryName = model.CategoryName,
            Description = model.Description,
            SortOrder = model.SortOrder,
            Children = model.Children.Select(MapToResponse).ToList()
        };
    }
}