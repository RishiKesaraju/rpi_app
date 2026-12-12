using Rpi.Entities.Models;

namespace Rpi.Data.Repositories;

public interface IUserCredentialRepository
{
    /// <summary>The credential for an email address, with its user loaded. Tracked, so changes can be saved.</summary>
    Task<UserCredential?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

    Task<UserCredential?> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default);

    Task AddAsync(UserCredential credential, CancellationToken cancellationToken = default);

    Task UpdateAsync(UserCredential credential, CancellationToken cancellationToken = default);
}
