using Rpi.Services.Abstractions;
using Rpi.Services.Exceptions;

namespace Rpi.Api.Infrastructure;

/// <summary>
/// Temporary stand-in for real authentication: reads the user id from the X-User-Id header.
/// Replace with a claims-based ICurrentUser once authentication is in place.
/// </summary>
public class HeaderCurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    public const string HeaderName = "X-User-Id";

    public int UserId =>
        int.TryParse(httpContextAccessor.HttpContext?.Request.Headers[HeaderName], out var id)
            ? id
            : throw new UnauthenticatedException($"Missing or invalid '{HeaderName}' header.");
}
