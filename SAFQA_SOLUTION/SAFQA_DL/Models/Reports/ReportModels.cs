namespace SAFQA_DL.Models.Reports;

public class OrdersTotalReportModel
{
    public int TotalOrders { get; set; }
}

public class OrdersByStatusReportModel
{
    public byte OrderStatus { get; set; }
    public string StatusName { get; set; } = string.Empty;
    public int TotalOrders { get; set; }
}

public class OrdersValueReportModel
{
    public decimal VerifiedPayments { get; set; }
    public decimal CompletedRefunds { get; set; }
    public decimal NetOrderValue { get; set; }
}

public class PurchasesTotalReportModel
{
    public decimal TotalPurchaseCost { get; set; }
}

public class InitialProductMarginReportModel
{
    public decimal GoodsSellingValue { get; set; }
    public decimal ActualPurchaseCost { get; set; }
    public decimal InitialProductMargin { get; set; }
}

public class TopProductReportModel
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int OrderCount { get; set; }
}

public class PurchasesBySupplierReportModel
{
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public int PurchaseCount { get; set; }
    public decimal TotalQuantity { get; set; }
    public decimal TotalPurchaseCost { get; set; }
}

public class RevenueBreakdownReportModel
{
    public decimal GoodsValue { get; set; }
    public decimal GoodsPurchaseCost { get; set; }
    public decimal InitialProductMargin { get; set; }
    public decimal DeliveryFees { get; set; }
}