using System.ComponentModel.DataAnnotations;

namespace Finly.Options
{
    public sealed class JwtOptions
    {
        public const string SectionName = "Jwt";

        [Required(ErrorMessage = "is required")]
        [MinLength(1, ErrorMessage = "must be not empty")]
        public string Issuer { get; set; } = string.Empty;

        [Required(ErrorMessage = "is required")]
        [MinLength(1, ErrorMessage = "must be not empty")]
        public string Audience { get; set; } = string.Empty;

        [Required(ErrorMessage = "is required")]
        [MinLength(1, ErrorMessage = "must be not empty")]
        public string PrivateKey { get; set; } = string.Empty;

        [Required(ErrorMessage = "is required")]
        [MinLength(1, ErrorMessage = "must be not empty")]
        public string PublicKey { get; set; } = string.Empty;

        [Range(1, 60, ErrorMessage = "must be between 1 and 60 minutes")]
        public int ExpirationMinutes { get; set; }
    }
}