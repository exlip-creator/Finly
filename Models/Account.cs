namespace Finly.Models
{
    public enum AccountCurrency
    {
        RUB,
        USD,
        EUR,
        JPY,
        CAD,
        CNY
    }

    public sealed class Account
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal StartBalance { get; set; } = decimal.Zero;
        public AccountCurrency Currency { get; set; } = AccountCurrency.RUB;
        public bool IsArchived { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public User User { get; set; } = null!;
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}