namespace Finly.Dtos
{
    public sealed record ReadTransaction(
        Guid Id,        
        Guid UserId,
        Guid AccountId,
        int CategoryId,
        decimal Amount,
        string Type,
        string Description,
        DateOnly Date,
        DateTime CreatedAt
    );
}