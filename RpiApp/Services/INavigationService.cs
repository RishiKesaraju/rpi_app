namespace RpiApp.Services;

public interface INavigationService
{
	Task GoToAsync(string route);
}
