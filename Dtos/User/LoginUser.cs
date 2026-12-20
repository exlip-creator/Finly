using System.ComponentModel.DataAnnotations;
using Finly.Validation.Attributes;

namespace Finly.Dtos
{
    public sealed class LoginUser
    {
        [Required(ErrorMessage = "{0}: is required")]
        [EmailFormat]
        public string? Email 
        { 
            get; 
            set => field = value?.Trim();
        }

        [Required(ErrorMessage = "{0}: is required")]
        public string? Password { get; set; }
    }
}