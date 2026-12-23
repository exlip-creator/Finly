using Finly.Data;
using Finly.Dtos;
using Finly.Errors;
using Finly.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Finly.Services
{
    public sealed class AuthService(
        ContextDB db, 
        IPasswordHasher<User> passwordHasher,
        ITokenService tokenService,
        DummyPasswordHash dummyPasswordHash
    ) : IAuthService
    {
        private static LoginResult InvalidCredentials() =>
            new LoginResult(
                null,
                ServiceStatus.InvalidCredentials,
                ErrorCodes.InvalidCredentials
            );

        public async Task<CreateResult<ReadUser>> RegisterAsync(
            CreateUser request,
            CancellationToken cancellationToken
        )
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

        public async Task<LoginResult> LoginAsync(
            LoginUser request, 
            CancellationToken cancellationToken
        )
        {
            var normalizedEmail = request.Email!.ToUpperInvariant();

            var user = await db.Users.AsNoTracking()
                .SingleOrDefaultAsync(user => 
                    user.NormalizedEmail == normalizedEmail, 
                    cancellationToken: cancellationToken
                );

            if (user is null)
            {
                _ = passwordHasher.VerifyHashedPassword(
                    dummyPasswordHash.DummyUser,
                    dummyPasswordHash.Hash,
                    request.Password!
                );

                return InvalidCredentials();
            }

            var verifyResult = passwordHasher.VerifyHashedPassword(
                user, 
                user.PasswordHash, 
                request.Password!
            );

            if (verifyResult == PasswordVerificationResult.Failed)
            {
                return InvalidCredentials();
            }

            if (verifyResult == PasswordVerificationResult.SuccessRehashNeeded)
            {
                bool isRehashed = await TryRehashPassword(user, request.Password!, cancellationToken);

                if (!isRehashed)
                {
                    return InvalidCredentials();
                }
            }

            var loginData = tokenService.GenerateToken(user.Id);

            return new LoginResult(
                loginData,
                ServiceStatus.Success
            );
        }

        private async Task<bool> TryRehashPassword(
            User user,
            string password,
            CancellationToken cancellationToken
        )
        {
            string oldHash = user.PasswordHash;
            string newHash = passwordHasher.HashPassword(user, password);

            int affectedRows = await db.Users.Where(u => u.Id == user.Id && u.PasswordHash == oldHash)
                .ExecuteUpdateAsync(setter =>
                    setter.SetProperty(u => u.PasswordHash, newHash),
                    cancellationToken
                );

            if (affectedRows == 0)
            {
                var currentUser = await db.Users.AsNoTracking()
                    .SingleOrDefaultAsync(
                        u => u.Id == user.Id,
                        cancellationToken
                    );

                if (currentUser is null)
                {
                    return false;
                }

                var retryResult = passwordHasher.VerifyHashedPassword(
                    currentUser, 
                    currentUser.PasswordHash,
                    password
                );

                if (retryResult == PasswordVerificationResult.Failed)
                {
                    return false;
                }
            }

            return true;
        }
    }
}