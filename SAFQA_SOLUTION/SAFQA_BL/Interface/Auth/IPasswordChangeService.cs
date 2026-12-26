using SAFQA_DL.Models;

namespace SAFQA_BL.Interfaces.Auth;

public interface IPasswordChangeService
{
    Task<PasswordChangeChannelModel?> GetChannelsAsync(int userId);

    Task<PasswordChangeResultModel> RequestOtpAsync(
        int userId,
        string channel,
        string currentPassword,
        string ipAddress);

    Task<PasswordChangeResultModel> ConfirmAsync(
        int userId,
        string otp,
        string newPassword,
        string ipAddress);
}