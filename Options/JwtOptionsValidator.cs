using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;

namespace Finly.Options
{
    public sealed class JwtOptionsValidator : IValidateOptions<JwtOptions>
    {
        private const string TestData = "Finly";
        private const int MinKeySize = 2048;

        public ValidateOptionsResult Validate(string? name, JwtOptions options)
        {
            if (string.IsNullOrWhiteSpace(options.PrivateKey))
            {
                return ValidateOptionsResult.Fail(
                    "JWT: PrivateKey is required."
                );
            }

            if (string.IsNullOrWhiteSpace(options.PublicKey))
            {
                return ValidateOptionsResult.Fail(
                    "JWT: PublicKey is required."
                );
            }

            using RSA privateKey = RSA.Create();
            using RSA publicKey = RSA.Create();

            var privateKeyResult = ImportKey(
                privateKey,
                options.PrivateKey,
                isPrivate: true
            );

            if (privateKeyResult.Failed)
            {
                return privateKeyResult;
            }

            var publicKeyResult = ImportKey(
                publicKey,
                options.PublicKey,
                isPrivate: false
            );

            if (publicKeyResult.Failed)
            {
                return publicKeyResult;
            }

            return ValidateKeyPair(privateKey, publicKey);
        }

        private static ValidateOptionsResult ImportKey(RSA rsa, string encodedKey, bool isPrivate)
        {
            string keyName = isPrivate
                ? nameof(JwtOptions.PrivateKey)
                : nameof(JwtOptions.PublicKey);

            try
            {
                byte[] pemBytes = Convert.FromBase64String(encodedKey);
                string pem = Encoding.UTF8.GetString(pemBytes);

                if (!PemEncoding.TryFind(pem, out var fields))
                {
                    return ValidateOptionsResult.Fail(
                        $"JWT: {keyName} has an invalid PEM format."
                    );
                }

                string label = pem[fields.Label];

                bool isValidKeyType = isPrivate
                    ? label is "PRIVATE KEY" or "RSA PRIVATE KEY"
                    : label is "PUBLIC KEY" or "RSA PUBLIC KEY";

                if (!isValidKeyType)
                {
                    return ValidateOptionsResult.Fail(
                        $"JWT: {keyName} has an incorrect key type."
                    );
                }

                rsa.ImportFromPem(pem);

                if (rsa.KeySize < MinKeySize)
                {
                    return ValidateOptionsResult.Fail(
                        $"JWT: {keyName} must be at least {MinKeySize} bits."
                    );
                }

                return ValidateOptionsResult.Success;
            }
            catch (FormatException)
            {
                return ValidateOptionsResult.Fail(
                    $"JWT: {keyName} is not valid Base64."
                );
            }
            catch (ArgumentException)
            {
                return ValidateOptionsResult.Fail(
                    $"JWT: {keyName} has an invalid PEM format."
                );
            }
            catch (CryptographicException)
            {
                return ValidateOptionsResult.Fail(
                    $"JWT: {keyName} is not a valid RSA key."
                );
            }
        }

        private static ValidateOptionsResult ValidateKeyPair(RSA privateKey, RSA publicKey)
        {
            try
            {
                byte[] testDataBytes = Encoding.UTF8.GetBytes(TestData);

                byte[] signature = privateKey.SignData(
                    testDataBytes,
                    HashAlgorithmName.SHA256,
                    RSASignaturePadding.Pkcs1
                );

                bool isVerified = publicKey.VerifyData(
                    testDataBytes,
                    signature,
                    HashAlgorithmName.SHA256,
                    RSASignaturePadding.Pkcs1
                );

                if (!isVerified)
                {
                    return ValidateOptionsResult.Fail(
                        "JWT: public and private keys do not match."
                    );
                }

                return ValidateOptionsResult.Success;
            }
            catch (CryptographicException)
            {
                return ValidateOptionsResult.Fail(
                    "JWT: failed to sign or verify test data."
                );
            }
        }
    }
}