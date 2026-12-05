using Finly.Data;
using Finly.Dtos;
using Finly.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Finly.Services
{
    public sealed class AuthService(ContextDB db, IPasswordHasher<User> passwordHasher) : IAuthService
    {
        public async Task<CreateResult<Guid>> RegisterAsync(CreateUser request)
        {
            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = request.Email!
            };

            user.PasswordHash = passwordHasher.HashPassword(user, request.Password!);

            db.Users.Add(user);

            try
            {
                await db.SaveChangesAsync();
            }
            catch (DbUpdateException exception)
                when (exception.InnerException is PostgresException
                {
                    SqlState: PostgresErrorCodes.UniqueViolation,
                    ConstraintName: "IX_Users_Email"
                })
            {
                db.Entry(user).State = EntityState.Detached;

                return new CreateResult<Guid>(
                    null,
                    CreateStatus.Conflict,
                    new Dictionary<string, string[]>
                    {
                        ["Email"] = ["already exists"]
                    }
                );
            }

            return new CreateResult<Guid>(
                user.Id,
                CreateStatus.Success,
                null
            );
        }
    }
}