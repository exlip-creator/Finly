namespace Finly.Dtos
{
    public sealed record ReadUser(
        Guid Id,
        string Email,
        DateTime CreatedAt
    );
}