using System.ComponentModel.DataAnnotations;
using Finly.Validation.Attributes;

namespace Finly.Dtos
{
    public sealed class CreateAccount
    {
        [Required(ErrorMessage = "{0}: is required")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "{0}: is required")]
        public decimal StartBalance { get; set; }

        [Required(ErrorMessage = "{0}: is required")]
        [Currency]
        public string? Currency { get; set; } 
    }
}