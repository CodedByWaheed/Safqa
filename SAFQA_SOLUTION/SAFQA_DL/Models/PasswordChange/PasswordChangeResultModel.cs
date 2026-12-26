namespace SAFQA_DL.Models;

public class PasswordChangeResultModel
{
    public bool Success { get; set; }
    public string Code { get; set; } = string.Empty;
    public int RetryAfter { get; set; }
}