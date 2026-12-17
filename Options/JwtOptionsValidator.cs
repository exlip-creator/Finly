using System.Text;
using Microsoft.Extensions.Options;

namespace Finly.Options
{
    public sealed class JwtOptionsValidator : IValidateOptions<JwtOptions>
    {
        public ValidateOptionsResult Validate(string? name, JwtOptions options)
        {
            byte[] privateKeyBytes = Convert.FromBase64String(options.PrivateKey);
            string privateKey = Encoding.UTF8.GetString(privateKeyBytes);
        }
    }
}