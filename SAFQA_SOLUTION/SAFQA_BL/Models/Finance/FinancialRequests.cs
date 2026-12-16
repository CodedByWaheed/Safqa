
namespace SAFQA_BL.Models.Finance;

public enum PaymentMethod : byte
{
    Cash = 1,
    BankTransfer = 2,
    EWallet = 3
}

public enum PaymentType : byte
{
    Advance = 1,
    Remaining = 2,
    Additional = 3,
    FullPayment = 4
}

public enum PaymentStatus : byte
{
    Pending = 1,
    Verified = 2,
    Rejected = 3
}

public enum RefundStatus : byte
{
    Pending = 1,
    Completed = 2,
    Rejected = 3
}

public enum PurchaseStatus : byte
{
    Planned = 1,
    Purchased = 2,
    Cancelled = 3
}

public class RecordPaymentRequest
{
    public byte PaymentType { get; set; }
    public byte PaymentMethod { get; set; }
    public decimal Amount { get; set; }
    public string? TransactionReference { get; set; }
    public string? Notes { get; set; }
    public DateTime? PaidAt { get; set; }
}

public class PaymentDecisionRequest
{
    public bool Approved { get; set; }
    public string? RejectionReason { get; set; }
}

public class PurchaseItemRequest
{
    public int OrderItemId { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitCost { get; set; }
}

public class PurchaseRequest
{
    public int SupplierId { get; set; }
    public string? Notes { get; set; }
    public List<PurchaseItemRequest> Items { get; set; } = [];
}

public class RefundRequest
{
    public int PaymentId { get; set; }
    public decimal Amount { get; set; }
    public string RefundReason { get; set; } = "";
    public string? Notes { get; set; }
}

public class RefundDecisionRequest
{
    public bool Approved { get; set; }
    public string? RejectionReason { get; set; }
    public string? TransactionReference { get; set; }
    public string? Notes { get; set; }
}
