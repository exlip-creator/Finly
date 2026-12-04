namespace Finly.Models
{
    public enum TransactionType
    {
        Income,
        Expense
    }

    public sealed class Transaction
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid AccountId { get; set; }
        public int CategoryId { get; set; }
        public decimal Amount { get; set; } = decimal.Zero;
        public TransactionType Type { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public User User { get; set; } = null!;
        public Account Account { get; set; } = null!;
        public Category Category { get; set; } = null!;
    }
}