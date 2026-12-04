namespace Finly.Dtos
{
    public sealed record ReadUser(
        Guid id,
        string Email,
        DateTime CreatedAt
    );
}