using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using RpiTracker.Api.Data;
using RpiTracker.Api.Models;

namespace RpiTracker.Api.Services;

public interface IAuthService
{
    Task<AppUser?> LoginAsync(string email, string password);
    Task<AppUser> RegisterAsync(string fullName, string title, string email, string password, int? managerId);
}

public class AuthService : IAuthService
{
    private const int Iterations = 100_000;
    private const int KeyLength = 32;

    private readonly RpiDbContext _db;

    public AuthService(RpiDbContext db)
    {
        _db = db;
    }

    public async Task<AppUser?> LoginAsync(string email, string password)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail);

        if (user is null || string.IsNullOrEmpty(user.PasswordHash) || string.IsNullOrEmpty(user.PasswordSalt))
            return null;

        return VerifyPassword(password, user.PasswordSalt, user.PasswordHash) ? user : null;
    }

    public async Task<AppUser> RegisterAsync(string fullName, string title, string email, string password, int? managerId)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();
        var existing = await _db.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail);
        if (existing is not null)
            throw new InvalidOperationException("An account with that email already exists.");

        var (hash, salt) = HashPassword(password);

        var user = new AppUser
        {
            FullName = fullName.Trim(),
            Title = title.Trim(),
            Email = email.Trim(),
            ManagerId = managerId,
            PasswordHash = hash,
            PasswordSalt = salt
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return user;
    }

    public static (string Hash, string Salt) HashPassword(string password)
    {
        var saltBytes = RandomNumberGenerator.GetBytes(16);
        var hashBytes = Rfc2898DeriveBytes.Pbkdf2(password, saltBytes, Iterations, HashAlgorithmName.SHA256, KeyLength);
        return (Convert.ToBase64String(hashBytes), Convert.ToBase64String(saltBytes));
    }

    private static bool VerifyPassword(string password, string saltBase64, string expectedHashBase64)
    {
        var salt = Convert.FromBase64String(saltBase64);
        var expected = Convert.FromBase64String(expectedHashBase64);
        var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, KeyLength);
        return actual.Length == expected.Length && CryptographicOperations.FixedTimeEquals(actual, expected);
    }
}
