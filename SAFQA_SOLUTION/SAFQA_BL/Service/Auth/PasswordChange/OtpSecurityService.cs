using System.Security.Cryptography;
using System.Text;
using SAFQA_BL.enums;
using Microsoft.Extensions.Configuration;

namespace SAFQA_BL.Services.Auth.PasswordChange;

public class OtpSecurityService
{
    private readonly byte[] _secret;

    public OtpSecurityService(IConfiguration configuration)
    {
        var secret = configuration["Security:OtpHmacKey"];

        if (string.IsNullOrWhiteSpace(secret))
            throw new InvalidOperationException("OTP HMAC key is missing.");

        _secret = Convert.FromBase64String(secret);

        if (_secret.Length < 32)
            throw new InvalidOperationException(
                "OTP HMAC key must contain at least 32 bytes.");
    }

    public string GenerateOtp()
    {
        var number = RandomNumberGenerator.GetInt32(0, 1_000_000);
        return number.ToString("D6");
    }

    public byte[] ComputeHash(int userId, string otp)
    {
        var payload = Encoding.UTF8.GetBytes($"{userId}:{otp}");

        return HMACSHA256.HashData(_secret, payload);
    }

    public bool Verify(int userId, string otp, byte[] storedHash)
    {
        var candidate = ComputeHash(userId, otp);

        return CryptographicOperations.FixedTimeEquals(
            candidate,
            storedHash);
    }

    public byte[] ComputeHash(OtpPurpose purpose, int userId, string otp) => purpose == OtpPurpose.PasswordChange
        ? ComputeHash(userId, otp) 
        : HMACSHA256.HashData(_secret, Encoding.UTF8.GetBytes($"{purpose}:{userId}:{otp}"));

    public byte[] ComputeAccountKey(string normalizedEmail) =>
        HMACSHA256.HashData(_secret, Encoding.UTF8.GetBytes($"recovery-account:{normalizedEmail}"));
}