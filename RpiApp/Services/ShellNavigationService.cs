namespace RpiApp.Services;

public sealed class ShellNavigationService : INavigationService
{
	public Task GoToAsync(string route) => Shell.Current.GoToAsync(route);
}
