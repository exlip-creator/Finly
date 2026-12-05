using Finly.Models;

namespace Finly.Dtos
{
    public sealed class QueryTransaction : QueryList
    {
        public DateOnly? From { get; set; }
        public DateOnly? To { get; set; }
        public int? Category { get; set; }
        public TransactionType? Type { get; set; }
    }
}