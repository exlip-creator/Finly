using Finly.Models;

namespace Finly.Dtos
{
    public sealed record ReadAccount(
        Guid Id,
        Guid UserId,
        string Name,
        decimal StartBalance,
        AccountCurrency Currency,
        bool IsArchived,
        DateTime CreatedAt
    );
}