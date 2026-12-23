using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Finly.Options
{
    public sealed class ConfigureJwtBearerOptions(IOptions<JwtOptions> jwtOptions) : IConfigureNamedOptions<JwtBearerOptions>
    {
        public void Configure(JwtBearerOptions options)
        {
            Configure(
                Microsoft.Extensions.Options.Options.DefaultName, 
                options
            );
        }

        public void Configure(string? name, JwtBearerOptions options)
        {
            if (name != JwtBearerDefaults.AuthenticationScheme)
            {
                return;
            }

            var jwt = jwtOptions.Value; 

            var securityKey = CreateSecurityKey(jwt.PublicKey);

            options.MapInboundClaims = false;

            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwt.Issuer,

                ValidateAudience = true,
                ValidAudience = jwt.Audience,

                ValidateLifetime = true,
                RequireExpirationTime = true,

                ValidateIssuerSigningKey = true,
                IssuerSigningKey = securityKey,

                RequireSignedTokens = true,
                ValidAlgorithms = [SecurityAlgorithms.RsaSha256],

                ClockSkew = TimeSpan.FromSeconds(30)
            };

            options.Events.OnTokenValidated = ValidateUserId;
            options.IncludeErrorDetails = false;
        }

        private static Task ValidateUserId(TokenValidatedContext context)
        {
            var sub = context.Principal?
                .FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

            if (!Guid.TryParse(sub, out var userId)
                || userId == Guid.Empty)
            {
                context.Fail("Invalid user identifier.");
            }

            return Task.CompletedTask;
        }

        private static RsaSecurityKey CreateSecurityKey(string publicKey)
        {
            byte[] publicKeyBytes = Convert.FromBase64String(publicKey);
            string publicKeyPem = Encoding.UTF8.GetString(publicKeyBytes);

            using RSA rsa = RSA.Create();
            rsa.ImportFromPem(publicKeyPem);

            return new RsaSecurityKey(
                rsa.ExportParameters(false)
            );
        }
    }
}