using Finly.Dtos;
using Finly.Options;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography;
using System.Text;

namespace Finly.Services
{
    public sealed class TokenService : ITokenService, IDisposable
    {
        private readonly RSA _privateKey;
        private readonly JwtOptions _options;
        private readonly SigningCredentials _signingCredentials;
        private readonly JsonWebTokenHandler _tokenHandler = new();

        private const string TokenType = "Bearer";

        public TokenService(IOptions<JwtOptions> options)
        {
            _options = options.Value;

            string privateKeyPem = Encoding.UTF8.GetString(Convert.FromBase64String(_options.PrivateKey));

            _privateKey = RSA.Create();

            try
            {
                _privateKey.ImportFromPem(privateKeyPem);

                _signingCredentials = new SigningCredentials(
                    new RsaSecurityKey(_privateKey),
                    SecurityAlgorithms.RsaSha256
                );
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        public LoginResponse GenerateToken(Guid userId)
        {
            if (userId == Guid.Empty)
            {
                throw new ArgumentException("UserId: must be not empty");
            }

            var now = DateTimeOffset.UtcNow;
            long seconds = now.ToUnixTimeSeconds();
            var restored = DateTimeOffset.FromUnixTimeSeconds(seconds);
            
            var issuedAt = restored.UtcDateTime;
            var expiresAt = issuedAt.AddMinutes(_options.ExpirationMinutes);

            Dictionary<string, object> claims = new()
            {
                [JwtRegisteredClaimNames.Sub] = userId.ToString(),
                [JwtRegisteredClaimNames.Jti] = Guid.NewGuid().ToString()
            };

            SecurityTokenDescriptor tokenDescriptor = new()
            {
                Issuer = _options.Issuer,
                Audience = _options.Audience,
                Claims = claims,
                IssuedAt = issuedAt,
                NotBefore = issuedAt,
                Expires = expiresAt,
                SigningCredentials = _signingCredentials
            };

            var token = _tokenHandler.CreateToken(tokenDescriptor);

            return new LoginResponse(
                token,
                expiresAt,
                TokenType
            );
        }

        public void Dispose()
        {
            _privateKey.Dispose();
        }
    }
}