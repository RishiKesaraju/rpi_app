using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RpiApp.Models;
using RpiApp.Services;

namespace RpiApp.ViewModels;

public partial class LoginViewModel(
	IRpiApiClient api,
	ISessionService session,
	INavigationService navigation) : ObservableObject
{
	[ObservableProperty]
	[NotifyPropertyChangedFor(nameof(HasError))]
	private string? errorMessage;

	[ObservableProperty]
	private bool isBusy;

	public ObservableCollection<LoginUser> Users { get; } = [];

	public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

	[RelayCommand]
	private async Task LoadAsync()
	{
		if (IsBusy)
			return;

		IsBusy = true;
		ErrorMessage = null;

		try
		{
			var users = await api.GetLoginUsersAsync();

			Users.Clear();
			foreach (var user in users)
				Users.Add(user);
		}
		catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
		{
			ErrorMessage = "Could not reach the server. Make sure the API is running and try again.";
		}
		finally
		{
			IsBusy = false;
		}
	}

	[RelayCommand]
	private async Task SelectUserAsync(LoginUser user)
	{
		session.SignIn(user);
		await navigation.GoToAsync(AppRoutes.Goals);
	}
}
