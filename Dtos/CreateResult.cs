namespace Finly.Dtos
{
    public sealed record CreateResult<TRead>(
        TRead? Data,
        ServiceStatus Status,
        string? ErrorCode = null,
        Dictionary<string, string[]>? Errors = null
    ) where TRead: class;
}