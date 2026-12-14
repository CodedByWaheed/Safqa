namespace SAFQA_BL.Models;

public class OrderPaginationModel
{
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalOrders { get; set; }
    public int TotalPages =>
        PageSize == 0 ? 0 : (int)Math.Ceiling((double)TotalOrders / PageSize);
}