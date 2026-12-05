namespace Finly.Dtos
{
    public sealed record ReadCategory(
        int Id,
        Guid UserId,
        string Name,
        string Description,
        bool IsArchived
    );
}