
public record UpdateCategoryRequest(
    int? ParentCategoryId,
    string CategoryName,
    string? Description,
    int SortOrder);