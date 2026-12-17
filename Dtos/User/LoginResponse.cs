namespace Finly.Dtos
{
    public sealed record LoginResponse(
        string Token,
        DateTime ExpiresAt,
        string TokenType
    );
}