namespace HSoft.SurfllarSchool.Web.Models.Auth
{
    public sealed record LoginRequest(string Email, string Password);

    public sealed record RefreshRequest(string RefreshToken);

    public sealed record LoginResponse(string TokenType, string AccessToken, long ExpiresIn, string RefreshToken);
}
