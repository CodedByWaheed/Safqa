namespace SAFQA_DL.Models;

public class OrderStatusHistoryModel
{
    public byte? OldStatus { get; set; }
    public byte NewStatus { get; set; }
    public DateTime ChangedAt { get; set; }
}