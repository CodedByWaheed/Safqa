namespace SAFQA_DL.Models.Finance;

public sealed class PurchaseDecisionResult
{
    public bool QualityAccepted { get; set; }

    public int? ReplacementPurchaseId { get; set; }

    public int? ReplacementSupplierId { get; set; }

    public string? ReplacementSupplierName { get; set; }

    public bool HasAlternative { get; set; }
}