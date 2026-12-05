namespace Finly.Dtos
{
    public sealed record PageResult<T> (
        int Page,
        int PageSize,
        int Total,
        int TotalPages,
        IReadOnlyList<T> Items
    );
}