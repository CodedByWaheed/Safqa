//namespace SAFQA_API.Models.Auth

    public record AuthResponse(
        string AccessToken,
        string RefreshToken,
        int ExpiresIn);
