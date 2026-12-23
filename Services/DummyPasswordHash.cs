using System.Security.Cryptography;
using Finly.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace Finly.Services
{
    public sealed class DummyPasswordHash
    {
        public User DummyUser { get; } = new();
        public string Hash { get; } 

        public DummyPasswordHash(IOptions<PasswordHasherOptions> options)
        {
            var passwordHasher = new PasswordHasher<User>(options);

            string dummyPassword = Convert.ToBase64String(
                RandomNumberGenerator.GetBytes(32)
            );

            Hash = passwordHasher.HashPassword(DummyUser, dummyPassword);
        }
    }
}