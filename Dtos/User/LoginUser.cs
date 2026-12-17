using System.ComponentModel.DataAnnotations;
using Finly.Validation;

namespace Finly.Dtos
{
    public sealed class LoginUser
    {
        [Required(ErrorMessage = "is required")]
        [EmailFormat]
        public string? Email 
        { 
            get; 
            set => field = value?.Trim();
        }

        [Required(ErrorMessage = "is required")]
        public string? Password { get; set; }
    }
}