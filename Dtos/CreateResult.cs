namespace Finly.Dtos
{
    public enum Status
    {
        Success,
        ValidationError,
        NotFound,
        Conflict,
        InvalidCredentials
    }

    public sealed record CreateResult<TRead>(
        TRead? Data,
        Status Status,
        string? ErrorCode = null,
        Dictionary<string, string[]>? Errors = null
    ) where TRead: class;
}