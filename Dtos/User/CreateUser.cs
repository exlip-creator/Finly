using System.ComponentModel.DataAnnotations;
using Finly.Validation.Attributes;

namespace Finly.Dtos
{
    public sealed class CreateUser
    {
        private const string _passwordPattern =
            @"\A(?=.*[a-zA-Z])" +
            @"(?=.*[0-9])" +
            @"(?=.*[!@#$%^&*()_+{}\[\]:;<>,.?~\\/-]).*\z";

        [Required(ErrorMessage = "{0}: is required")]
        [EmailFormat]
        public string? Email 
        { 
            get;
            set => field = value?.Trim(); 
        } 

        [Required(ErrorMessage = "{0}: is required")]
        [MinLength(8, ErrorMessage = "{0}: must be at least {1} characters long")]
        [RegularExpression(
            _passwordPattern, 
            ErrorMessage = "{0}: must contain at least one letter, one number, and one special character")]
        public string? Password { get; set; }
    }
}