namespace SAFQA_DL.Models.Bidding;

public sealed class TraderOpenRoundItemData
{
    public int RoundId { get; set; }

    public int OrderId { get; set; }

    public int RoundNumber { get; set; }

    public DateTime? ActivatedAt { get; set; }

    public DateTime? ExpiresAt { get; set; }

    public int RoundItemId { get; set; }

    public int OrderItemId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string UnitName { get; set; } = string.Empty;

    public decimal RequestedQuantity { get; set; }

    public decimal? LowestCompetitorPrice { get; set; }

    public decimal? MyCurrentPrice { get; set; }
}