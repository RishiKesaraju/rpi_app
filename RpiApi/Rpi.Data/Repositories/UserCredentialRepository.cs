using Microsoft.EntityFrameworkCore;
using Rpi.Entities.Models;

namespace Rpi.Data.Repositories;

public class UserCredentialRepository(RpiDbContext context) : IUserCredentialRepository
{
    public Task<UserCredential?> GetByEmailAsync(string email, CancellationToken cancellationToken = default) =>
        context.UserCredentials
            .Include(c => c.User)
            .FirstOrDefaultAsync(c => c.User.Email == email, cancellationToken);

    public Task<UserCredential?> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default) =>
        context.UserCredentials
            .FirstOrDefaultAsync(c => c.UserId == userId, cancellationToken);

    public async Task AddAsync(UserCredential credential, CancellationToken cancellationToken = default)
    {
        context.UserCredentials.Add(credential);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(UserCredential credential, CancellationToken cancellationToken = default)
    {
        context.UserCredentials.Update(credential);
        await context.SaveChangesAsync(cancellationToken);
    }
}
