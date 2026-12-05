namespace Finly.Dtos
{
    public enum CreateStatus
    {
        Success,
        ValidationError,
        NotFound,
        Conflict
    }

    public sealed record CreateResult<TId>(
        TId? Id,
        CreateStatus Status,
        Dictionary<string, string[]>? Errors
    ) where TId: struct;
}