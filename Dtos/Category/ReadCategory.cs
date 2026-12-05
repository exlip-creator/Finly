namespace Finly.Dtos
{
    public sealed record ReadCategory(
        int Id,
        string Name,
        string? Description,
        bool IsArchived
    );
}