using System.ComponentModel.DataAnnotations;
using Finly.Validation.Attributes;

namespace Finly.Dtos
{
    public sealed class CreateAccount
    {
        [Required(ErrorMessage = "is required")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "is required")]
        public decimal StartBalance { get; set; }

        [Required(ErrorMessage = "is required")]
        [Currency]
        public string? Currency { get; set; } 
    }
}