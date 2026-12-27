namespace SAFQA_DL.Interfaces;

public interface IContactVerificationRepository
{
    Task<(string Status, string? Destination)> IssueAsync(int userId, string channel, byte[] hash, string ip);
    Task<bool> ConfirmAsync(int userId, string channel, byte[] hash, string ip);
}