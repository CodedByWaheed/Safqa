namespace SAFQA_API.DTOs.Orders;

public class OrderPaginationDto
{
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalOrders { get; set; }
    public int TotalPages { get; set; }
}