namespace SAFQA_DL.Models;

public sealed record RecoveryMessage(
    long QueueId, string Kind, byte[]? AccountKey, string? Email,
    int? UserId, string Channel, DateTime CreatedAt);