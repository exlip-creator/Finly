namespace Finly.Dtos
{
    public sealed record LoginResult(
        LoginResponse? Data,
        ServiceStatus Status,
        string? ErrorCode = null
    );
}