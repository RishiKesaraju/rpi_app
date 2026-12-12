using RpiApp.Models;

namespace RpiApp.Services;

public sealed class SessionService : ISessionService
{
	public LoginUser? CurrentUser { get; private set; }

	public bool IsSignedIn => CurrentUser is not null;

	public void SignIn(LoginUser user) => CurrentUser = user;

	public void SignOut() => CurrentUser = null;
}
