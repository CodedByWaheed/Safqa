using SAFQA_DL.Models;

namespace SAFQA_DL.Interfaces;

public interface IPasswordChangeRepository
{
    Task<PasswordChangeChannelModel?> GetChannelsAsync(int userId);

    Task<int> GetPasswordLockRemainingSecondsAsync(int userId);

    Task<PasswordChangeResultModel> RecordPasswordFailureAsync(
        int userId,
        string ipAddress);

    Task ResetPasswordFailuresAsync(int userId);

    Task<PasswordChangeResultModel> ReserveOtpAsync(
        PasswordChangeOtpReservationModel reservation);

    Task InvalidateOtpAsync(int userId);

    Task<PasswordChangeResultModel> CompleteAsync(
        int userId,
        byte[] candidateOtpHash,
        string newPasswordHash,
        string ipAddress);
}