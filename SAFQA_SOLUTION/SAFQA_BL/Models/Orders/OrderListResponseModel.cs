using SAFQA_DL.Models;

namespace SAFQA_BL.Models;

public class OrderListResponseModel
{
    public List<OrderListItemModel> Items { get; set; } = [];
    public OrderPaginationModel Pagination { get; set; } = new();
}