using System.ComponentModel.DataAnnotations;

namespace SAFQA_API.DTOs.Finance;

public sealed class PurchaseQualityDecisionDto
{
    public bool QualityAccepted { get; set; }

    [StringLength(500)]
    public string? Notes { get; set; }
}