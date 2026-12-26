//using System.Security.Cryptography;
//using System.Text;
//using SAFQA_BL.Interfaces.Auth;

//namespace SAFQA_BL.Services.Auth.PasswordRecovery;

//public sealed class PwnedPasswordPolicy : IPasswordPolicy
//{
//    private static readonly HashSet<string> Common = new(StringComparer.OrdinalIgnoreCase)
//    {
//        "password", "password1", "password123", "12345678", "123456789", "1234567890",
//        "qwerty123", "11111111", "iloveyou", "admin123", "safqa123", "abc12345"
//    };
//    private readonly HttpClient _http;
//    public PwnedPasswordPolicy(HttpClient http) => _http = http;

//    public async Task<bool> IsAcceptableAsync(string password, CancellationToken ct)
//    {
//        if (password.Length is < 8 or > 128 || Common.Contains(password)) return false;

//        // k-anonymity: يُرسل أول 5 أحرف فقط من SHA-1
//        var hash = Convert.ToHexString(SHA1.HashData(Encoding.UTF8.GetBytes(password)));
//        try
//        {
//            var body = await _http.GetStringAsync($"range/{hash[..5]}", ct);
//            return !body.Split('\n').Any(line =>
//            {
//                var p = line.Trim().Split(':');
//                return p.Length == 2 && p[0] == hash[5..] && p[1] != "0";
//            });
//        }
//        catch (Exception e) when (e is HttpRequestException or TaskCanceledException && !ct.IsCancellationRequested)
//        {
//            return true; // fail-open: تبقى القائمة المحلية. غيّرها إن أردت fail-closed
//        }
//    }
//}
using SAFQA_BL.Interfaces.Auth;

namespace SAFQA_BL.Services.Auth.PasswordRecovery;

public sealed class CommonPasswordPolicy : IPasswordPolicy
{
    private static readonly HashSet<string> Common = new(StringComparer.OrdinalIgnoreCase)
    {
        "password", "password1", "password123",/*, "12345678", "123456789", "1234567890",*/
        "qwerty123", "11111111", "iloveyou", "admin123", "safqa123", "abc12345"
    };

    public Task<bool> IsAcceptableAsync(string password, CancellationToken ct) =>
        Task.FromResult(password.Length is >= 8 and <= 128 && !Common.Contains(password));
}