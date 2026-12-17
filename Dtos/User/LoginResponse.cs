namespace Finly.Dtos
{
    public sealed record LoginResponse(
        string AccessToken,
        DateTime ExpiresAt,
        string TokenType
    );
}