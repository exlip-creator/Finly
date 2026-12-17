using Finly.Data;
using Finly.Dtos;
using Finly.Errors;
using Finly.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Finly.Services
{
    public sealed class AuthService(ContextDB db, IPasswordHasher<User> passwordHasher) : IAuthService
    {
        public async Task<CreateResult<ReadUser>> RegisterAsync(
            CreateUser request,
            CancellationToken cancellationToken)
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
                await db.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException exception)
                when (exception.InnerException is PostgresException
                {
                    SqlState: PostgresErrorCodes.UniqueViolation,
                    ConstraintName: "IX_Users_Email"
                })
            {
                db.Entry(user).State = EntityState.Detached;

                return new CreateResult<ReadUser>(
                    null,
                    ServiceStatus.Conflict,
                    ErrorCodes.EmailAlreadyExists
                );
            }

            var newUser = new ReadUser(
                user.Id,
                user.Email,
                user.CreatedAt
            );

            return new CreateResult<ReadUser>(
                newUser,
                ServiceStatus.Success
            );
        }
    }
}