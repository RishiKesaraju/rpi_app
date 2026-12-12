using Rpi.Data.Repositories;
using Rpi.Entities.Models;
using Rpi.Services.Abstractions;
using Rpi.Services.Contracts;
using Rpi.Services.Exceptions;

namespace Rpi.Services.Implementations;

public class AuthService(
    IUserCredentialRepository credentials,
    IUserRepository users,
    IPasswordHasher hasher) : IAuthService
{
    private const int MaxFailedAttempts = 5;

    // One message for every failure, so the response never reveals whether the email exists.
    private const string InvalidMessage = "Invalid email or password.";

    public async Task<LoginUserResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var credential = await credentials.GetByEmailAsync(request.Email.Trim(), cancellationToken);

        if (credential is null || !credential.User.IsActive)
            throw new UnauthenticatedException(InvalidMessage);

        if (credential.FailedLoginAttempt >= MaxFailedAttempts)
            throw new UnauthenticatedException("This account is locked after too many failed attempts. Please contact an administrator.");

        if (!hasher.Verify(request.Password, credential.PasswordHash, credential.PasswordSalt))
        {
            credential.FailedLoginAttempt++;
            await credentials.UpdateAsync(credential, cancellationToken);
            throw new UnauthenticatedException(InvalidMessage);
        }

        if (credential.FailedLoginAttempt != 0)
        {
            credential.FailedLoginAttempt = 0;
            await credentials.UpdateAsync(credential, cancellationToken);
        }

        var user = credential.User;
        var directReports = await users.GetDirectReportsAsync(user.UserId, cancellationToken);

        return new LoginUserResponse(user.UserId, $"{user.FirstName} {user.LastName}", user.JobTitle, directReports.Count > 0);
    }

    public async Task SetPasswordAsync(int userId, string password, CancellationToken cancellationToken = default)
    {
        _ = await users.GetByIdAsync(userId, cancellationToken)
            ?? throw new NotFoundException($"User {userId} was not found.");

        var (hash, salt) = hasher.Hash(password);
        var existing = await credentials.GetByUserIdAsync(userId, cancellationToken);

        if (existing is null)
        {
            await credentials.AddAsync(new UserCredential { UserId = userId, PasswordHash = hash, PasswordSalt = salt }, cancellationToken);
            return;
        }

        existing.PasswordHash = hash;
        existing.PasswordSalt = salt;
        existing.PasswordChangedAt = DateTime.UtcNow;
        existing.FailedLoginAttempt = 0;
        await credentials.UpdateAsync(existing, cancellationToken);
    }
}
