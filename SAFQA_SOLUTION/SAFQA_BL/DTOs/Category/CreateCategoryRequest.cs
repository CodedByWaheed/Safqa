
public record CreateCategoryRequest(
    int? ParentCategoryId,
    string CategoryName,
    string? Description,
    int SortOrder);