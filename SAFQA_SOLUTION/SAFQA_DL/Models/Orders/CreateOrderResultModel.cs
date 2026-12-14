namespace SAFQA_DL.Models;

public class CreateOrderResultModel
{
    public int OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public byte OrderStatus { get; set; }
    public DateTime CreatedAt { get; set; }
}
