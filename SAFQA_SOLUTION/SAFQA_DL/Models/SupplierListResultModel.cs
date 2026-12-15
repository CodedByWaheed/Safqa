namespace SAFQA_DL.Models;

public class SupplierListResultModel
{
    public List<SupplierModel> Items { get; set; } = [];

    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }

    public int TotalPages =>
        (int)Math.Ceiling((double)TotalCount / PageSize);
}