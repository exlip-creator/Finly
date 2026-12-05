using Finly.Models;

namespace Finly.Dtos
{
    public sealed class QueryAccount : QueryList
    {
        public AccountCurrency? Currency { get; set; }
        public bool? IsArchived { get; set; }
    }
}