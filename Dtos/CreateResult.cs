namespace Finly.Dtos
{
    public enum CreateStatus
    {
        Success,
        ValidationError,
        NotFound,
        Conflict
    }

    public sealed record CreateResult<TRead>(
        TRead? Data,
        CreateStatus Status,
        string? ErrorCode = null,
        Dictionary<string, string[]>? Errors = null
    ) where TRead: class;
}