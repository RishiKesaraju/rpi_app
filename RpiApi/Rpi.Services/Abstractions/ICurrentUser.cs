namespace Rpi.Services.Abstractions;

/// <summary>The authenticated user making the current request.</summary>
public interface ICurrentUser
{
    /// <exception cref="Exceptions.UnauthenticatedException">No user could be identified.</exception>
    int UserId { get; }
}
