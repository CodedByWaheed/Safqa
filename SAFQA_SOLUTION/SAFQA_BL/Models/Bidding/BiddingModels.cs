//namespace SAFQA_BL.Models.Bidding;

//public sealed class CreateBiddingRoundRequest
//{
//    public int OrderId { get; set; }
//}

//public sealed class SaveBidItemRequest
//{
//    public int RoundId { get; set; }
//    public int OrderItemId { get; set; }
//    public decimal OfferedUnitPrice { get; set; }
//}

//public sealed class WithdrawBidItemRequest
//{
//    public int RoundId { get; set; }
//    public int OrderItemId { get; set; }
//}

//public sealed class CloseBiddingRoundRequest
//{
//    public bool CloseEarly { get; set; }
//}

//public sealed class ExcludeBidItemRequest
//{
//    public long BidItemId { get; set; }
//    public string Reason { get; set; } = "";
//}

//public sealed class CancelBiddingRoundRequest
//{
//    public string Reason { get; set; } = "";
//}

//public sealed class CreateCustomerQuoteRequest
//{
//    public decimal PlatformPercentage { get; set; }
//    public decimal DeliveryFee { get; set; }
//}

//public sealed class RecordQuoteDecisionRequest
//{
//    public bool Approved { get; set; }
//    public string? Reason { get; set; }
//}

//public sealed class BiddingRoundCreated
//{
//    public int RoundId { get; set; }
//    public int RoundNumber { get; set; }
//}

//public sealed class BiddingRoundResult
//{
//    public bool IsComplete { get; set; }
//    public bool RequiresLegacyFallback { get; set; }
//}

//public sealed class BiddingQuoteResult
//{
//    public long QuoteId { get; set; }
//    public string QuoteNumber { get; set; } = "";
//    public decimal Subtotal { get; set; }
//    public decimal DeliveryFee { get; set; }
//    public decimal TotalAmount { get; set; }
//}

//public sealed class BiddingRoundItemView
//{
//    public int RoundId { get; set; }
//    public int OrderId { get; set; }
//    public byte RoundStatus { get; set; }

//    public DateTime? ActivatedAt { get; set; }
//    public DateTime? ExpiresAt { get; set; }

//    public int OrderItemId { get; set; }
//    public string ProductName { get; set; } = "";
//    public string UnitName { get; set; } = "";
//    public decimal RequestedQuantity { get; set; }

//    // Admin results only
//    public int? SupplierId { get; set; }
//    public string? SupplierName { get; set; }

//    public long? BidItemId { get; set; }
//    public decimal? OfferedUnitPrice { get; set; }
//    public DateTime? SubmittedAt { get; set; }
//    public byte? BidItemStatus { get; set; }
//    public int? PriceRank { get; set; }
//}

//public sealed class TraderOpenRoundItem
//{
//    public int RoundId { get; set; }
//    public int OrderId { get; set; }
//    public int RoundNumber { get; set; }

//    public DateTime? ActivatedAt { get; set; }
//    public DateTime? ExpiresAt { get; set; }

//    public int RoundItemId { get; set; }
//    public int OrderItemId { get; set; }

//    public string ProductName { get; set; } = "";
//    public string UnitName { get; set; } = "";
//    public decimal RequestedQuantity { get; set; }
//}

//public sealed class MyBidItemView
//{
//    public int OrderItemId { get; set; }
//    public string ProductName { get; set; } = "";
//    public string UnitName { get; set; } = "";
//    public decimal RequestedQuantity { get; set; }

//    public decimal? OfferedUnitPrice { get; set; }
//    public byte BidItemStatus { get; set; }

//    public DateTime SubmittedAt { get; set; }
//    public DateTime LastUpdatedAt { get; set; }
//}

//public sealed class CustomerQuoteHeaderView
//{
//    public long QuoteId { get; set; }
//    public string QuoteNumber { get; set; } = "";
//    public byte QuoteStatus { get; set; }

//    public DateTime CreatedAt { get; set; }
//    public DateTime? SentAt { get; set; }

//    public decimal Subtotal { get; set; }
//    public decimal DeliveryFee { get; set; }
//    public decimal TotalAmount { get; set; }
//}

//public sealed class CustomerQuoteItemView
//{
//    public string ProductName { get; set; } = "";
//    public string UnitName { get; set; } = "";

//    public decimal Quantity { get; set; }
//    public decimal CustomerUnitPrice { get; set; }
//    public decimal LineTotal { get; set; }
//}

//public sealed class CustomerQuoteView
//{
//    public CustomerQuoteHeaderView Header { get; set; } = new();
//    public List<CustomerQuoteItemView> Items { get; set; } = new();
//}