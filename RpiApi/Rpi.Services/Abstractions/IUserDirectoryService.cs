using Rpi.Services.Contracts;

namespace Rpi.Services.Abstractions;

public interface IUserDirectoryService
{
    /// <summary>All active users, for the development login picker.</summary>
    Task<IReadOnlyList<LoginUserResponse>> GetLoginUsersAsync(CancellationToken cancellationToken = default);
}
