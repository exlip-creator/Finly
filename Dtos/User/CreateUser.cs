using System.ComponentModel.DataAnnotations;

namespace Finly.Dtos
{
    public sealed class CreateUser
    {
        private const string _emailPattern = 
            @"\A(?=.{1,254}\z)(?=[^@]{1,64}@)" +
            @"[A-Za-z0-9!#$%&'*+/=?^_`{|}~-]+" +
            @"(?:\.[A-Za-z0-9!#$%&'*+/=?^_`{|}~-]+)*" +
            @"@(?:[A-Za-z0-9](?:[A-Za-z0-9-]{0,61}[A-Za-z0-9])?\.)+" +
            @"[A-Za-z]{2,63}\z";

        private const string _passwordPattern =
            @"\A(?=.*[a-zA-Z])" +
            @"(?=.*[0-9])" +
            @"(?=.*[!@#$%^&*()_+{}\[\]:;<>,.?~\\/-]).*\z";

        [Required(ErrorMessage = "is required")]
        [RegularExpression(_emailPattern, ErrorMessage = "invalid email format")]
        public string? Email { get; set; } 

        [Required(ErrorMessage = "is required.")]
        [MinLength(8, ErrorMessage = "must be at least 8 characters long")]
        [RegularExpression(
            _passwordPattern, 
            ErrorMessage = "must contain at least one letter, one number, and one special character"
        )]
        public string? Password { get; set; }
    }
}