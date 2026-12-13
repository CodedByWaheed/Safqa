
public class CategoryResponse
{
    public int CategoryId { get; set; }
    public int? ParentCategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int SortOrder { get; set; }

    public List<CategoryResponse> Children { get; set; } = new();
}