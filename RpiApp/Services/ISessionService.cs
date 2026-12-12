using RpiApp.Models;

namespace RpiApp.Services;

public interface ISessionService
{
	LoginUser? CurrentUser { get; }

	bool IsSignedIn { get; }

	void SignIn(LoginUser user);

	void SignOut();
}
