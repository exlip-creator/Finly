using Finly.Models;

namespace Finly.Dtos
{
    public sealed record ReadAccount(
        Guid Id,
        string Name,
        decimal Balance,
        string Currency,
        bool IsArchived,
        DateTime CreatedAt
    );
}