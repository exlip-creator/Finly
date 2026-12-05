using System.ComponentModel.DataAnnotations;
using Finly.Validation.Attributes;

namespace Finly.Dtos
{
    public sealed class CreateTransaction
    {
        [Required(ErrorMessage = "is required")]
        public Guid? AccountId { get; set; }

        [Required(ErrorMessage = "is required")]
        [Range(0, int.MaxValue, ErrorMessage = "must be greater or equal 0")]
        public int? CategoryId { get; set; }

        [Required(ErrorMessage = "is required")]
        [TransactionType]
        public string? Type { get; set; }

        [Required(ErrorMessage = "is required")]
        [PositiveAmount]
        public decimal? Amount { get; set; }

        [Required(ErrorMessage = "is required")]
        public string? Description { get; set; }
        public DateOnly? Date { get; set; }
    }
}