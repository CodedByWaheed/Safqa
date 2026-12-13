namespace SAFQA_DL.Models;

public class UnitDataModel
{
    public int UnitId { get; set; }
    public string UnitName { get; set; } = string.Empty;
    public string? UnitSymbol { get; set; }
    public bool IsActive { get; set; }
}