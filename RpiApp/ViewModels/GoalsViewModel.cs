using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RpiApp.Models;
using RpiApp.Services;

namespace RpiApp.ViewModels;

public partial class GoalsViewModel(
	IRpiApiClient api,
	ISessionService session,
	IGoalEditor editor,
	IDialogService dialogs,
	INavigationService navigation) : ObservableObject
{
	[ObservableProperty]
	[NotifyPropertyChangedFor(nameof(HasError), nameof(IsEmpty))]
	private string? errorMessage;

	[ObservableProperty]
	[NotifyPropertyChangedFor(nameof(IsEmpty))]
	private bool isBusy;

	[ObservableProperty]
	private string goalCount = "0";

	[ObservableProperty]
	private string totalWeight = "0%";

	[ObservableProperty]
	private string attentionCount = "0";

	public ObservableCollection<GoalItem> Goals { get; } = [];

	public string UserName => session.CurrentUser?.FullName ?? string.Empty;

	public string UserInitials => session.CurrentUser?.Initials ?? string.Empty;

	public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

	public bool IsEmpty => !IsBusy && !HasError && Goals.Count == 0;

	public void RefreshUser()
	{
		OnPropertyChanged(nameof(UserName));
		OnPropertyChanged(nameof(UserInitials));
	}

	[RelayCommand]
	private async Task LoadAsync()
	{
		if (IsBusy)
			return;

		IsBusy = true;
		ErrorMessage = null;

		try
		{
			var goals = await api.GetMyGoalsAsync();

			Goals.Clear();
			foreach (var goal in goals)
				Goals.Add(goal);
		}
		catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
		{
			ErrorMessage = "Could not reach the server. Make sure the API is running and try again.";
		}
		catch (ApiException ex)
		{
			ErrorMessage = ex.Message;
		}
		finally
		{
			IsBusy = false;
			UpdateSummary();
		}
	}

	[RelayCommand]
	private async Task AddAsync()
	{
		if (await editor.EditAsync(null))
			await LoadAsync();
	}

	[RelayCommand]
	private async Task EditAsync(GoalItem goal)
	{
		if (await editor.EditAsync(goal))
			await LoadAsync();
	}

	[RelayCommand]
	private async Task DeleteAsync(GoalItem goal)
	{
		var confirmed = await dialogs.ConfirmAsync(
			"Delete goal", $"Delete “{goal.Title}”? This can't be undone from the app.", "Delete", "Cancel");
		if (!confirmed)
			return;

		try
		{
			await api.DeleteGoalAsync(goal.GoalId);
			Goals.Remove(goal);
			UpdateSummary();
		}
		catch (Exception ex) when (ex is ApiException or HttpRequestException or TaskCanceledException)
		{
			await dialogs.AlertAsync("Couldn't delete the goal", ex is ApiException ? ex.Message : "The server could not be reached.");
		}
	}

	[RelayCommand]
	private async Task SignOutAsync()
	{
		session.SignOut();
		Goals.Clear();
		UpdateSummary();
		await navigation.GoToAsync(AppRoutes.Login);
	}

	private void UpdateSummary()
	{
		GoalCount = Goals.Count.ToString();
		TotalWeight = $"{Goals.Sum(g => g.Weight ?? 0):0.##}%";
		AttentionCount = Goals.Count(g => g.DueTone is DueTone.Soon or DueTone.Overdue).ToString();
		OnPropertyChanged(nameof(IsEmpty));
	}
}
