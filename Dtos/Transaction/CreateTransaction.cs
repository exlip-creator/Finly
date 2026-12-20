using System.ComponentModel.DataAnnotations;
using Finly.Validation.Attributes;

namespace Finly.Dtos
{
    public sealed class CreateTransaction
    {
        [Required(ErrorMessage = "{0}: is required")]
        public Guid? AccountId { get; set; }

        [Required(ErrorMessage = "{0}: is required")]
        [Range(0, int.MaxValue, ErrorMessage = "{0}: must be greater or equal {1}")]
        public int? CategoryId { get; set; }

        [Required(ErrorMessage = "{0}: is required")]
        [TransactionType]
        public string? Type { get; set; }

        [Required(ErrorMessage = "{0}: is required")]
        [PositiveAmount]
        public decimal? Amount { get; set; }

        [Required(ErrorMessage = "{0}: is required")]
        public string? Description { get; set; }
        public DateOnly? Date { get; set; }
    }
}