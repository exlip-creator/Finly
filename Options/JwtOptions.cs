using System.ComponentModel.DataAnnotations;

namespace Finly.Options
{
    public sealed class JwtOptions
    {
        public const string SectionName = "Jwt";

        [Required(ErrorMessage = "{0}: is required")]
        public string Issuer { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0}: is required")]
        public string Audience { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0}: is required")]
        public string PrivateKey { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0}: is required")]
        public string PublicKey { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0}: is required")]
        [Range(1, 60, ErrorMessage = "{0}: must be between {1} and {2} minutes")]
        public int ExpirationMinutes { get; set; }
    }
}