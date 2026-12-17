namespace Finly.Dtos
{
    public sealed record LoginResult(
        LoginResponse? Data,
        Status Status,
        string? ErrorCode = null
    );
}