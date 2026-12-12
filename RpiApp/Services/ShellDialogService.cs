namespace RpiApp.Services;

public sealed class ShellDialogService : IDialogService
{
	public Task<bool> ConfirmAsync(string title, string message, string accept, string cancel) =>
		Shell.Current.DisplayAlert(title, message, accept, cancel);

	public Task AlertAsync(string title, string message) =>
		Shell.Current.DisplayAlert(title, message, "OK");
}
