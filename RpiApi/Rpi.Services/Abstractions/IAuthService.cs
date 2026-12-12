using Rpi.Services.Contracts;

namespace Rpi.Services.Abstractions;

public interface IAuthService
{
    /// <summary>Checks an email and password and returns the signed-in user. Throws when they do not match.</summary>
    Task<LoginUserResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);

    /// <summary>Creates or replaces a user's password (used by the development helper until there is a manage-employees page).</summary>
    Task SetPasswordAsync(int userId, string password, CancellationToken cancellationToken = default);
}
