using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RpiApp.Models;
using RpiApp.Services;

namespace RpiApp.ViewModels;

public partial class GoalFormViewModel(IRpiApiClient api) : ObservableObject
{
	private GoalItem? existing;

	[ObservableProperty]
	private string pageTitle = "New goal";

	[ObservableProperty]
	[NotifyPropertyChangedFor(nameof(IsCreate))]
	private bool isEdit;

	[ObservableProperty]
	private string title = string.Empty;

	[ObservableProperty]
	private string? description;

	[ObservableProperty]
	private string? expectedResult;

	[ObservableProperty]
	private bool hasStartDate;

	[ObservableProperty]
	private DateTime startDate = DateTime.Today;

	[ObservableProperty]
	private bool hasTargetDate;

	[ObservableProperty]
	private DateTime targetDate = DateTime.Today.AddMonths(3);

	[ObservableProperty]
	private string? weightText;

	[ObservableProperty]
	private FiscalYearItem? selectedFiscalYear;

	[ObservableProperty]
	[NotifyPropertyChangedFor(nameof(HasError))]
	private string? errorMessage;

	[ObservableProperty]
	private bool isBusy;

	public ObservableCollection<FiscalYearItem> FiscalYears { get; } = [];

	public bool IsCreate => !IsEdit;

	public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

	/// <summary>Raised with true when the goal was saved, false when the form was cancelled.</summary>
	public event Action<bool>? Closed;

	public async Task InitializeAsync(GoalItem? goal)
	{
		existing = goal;
		IsEdit = goal is not null;
		PageTitle = IsEdit ? "Edit goal" : "New goal";

		if (goal is not null)
		{
			Title = goal.Title;
			Description = goal.Description;
			ExpectedResult = goal.ExpectedResult;
			HasStartDate = goal.StartDate.HasValue;
			StartDate = goal.StartDate?.ToDateTime(TimeOnly.MinValue) ?? DateTime.Today;
			HasTargetDate = goal.TargetDate.HasValue;
			TargetDate = goal.TargetDate?.ToDateTime(TimeOnly.MinValue) ?? DateTime.Today.AddMonths(3);
			WeightText = goal.Weight?.ToString("0.##", CultureInfo.CurrentCulture);
			return;
		}

		await LoadFiscalYearsAsync();
	}

	private async Task LoadFiscalYearsAsync()
	{
		try
		{
			var years = await api.GetFiscalYearsAsync();
			FiscalYears.Clear();
			foreach (var year in years)
				FiscalYears.Add(year);

			SelectedFiscalYear = FiscalYears.FirstOrDefault();
			if (SelectedFiscalYear is null)
				ErrorMessage = "There is no active fiscal year to add goals to.";
		}
		catch (Exception ex) when (ex is ApiException or HttpRequestException or TaskCanceledException)
		{
			ErrorMessage = "Could not load fiscal years. Check your connection and reopen this form.";
		}
	}

	[RelayCommand]
	private async Task SaveAsync()
	{
		if (IsBusy)
			return;

		if (!TryBuildInput(out var input, out var error))
		{
			ErrorMessage = error;
			return;
		}

		IsBusy = true;
		ErrorMessage = null;

		try
		{
			if (existing is null)
				await api.CreateGoalAsync(input.ToCreate(SelectedFiscalYear!.FiscalYearId));
			else
				await api.UpdateGoalAsync(existing.GoalId, input.ToUpdate());

			Closed?.Invoke(true);
		}
		catch (ApiException ex)
		{
			ErrorMessage = ex.Message;
		}
		catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
		{
			ErrorMessage = "Could not reach the server. Try again.";
		}
		finally
		{
			IsBusy = false;
		}
	}

	[RelayCommand]
	private void Cancel() => Closed?.Invoke(false);

	private bool TryBuildInput(out GoalFormInput input, out string? error)
	{
		input = default!;
		error = null;

		var trimmedTitle = Title?.Trim();
		if (string.IsNullOrEmpty(trimmedTitle))
		{
			error = "Please enter a title.";
			return false;
		}

		if (existing is null && SelectedFiscalYear is null)
		{
			error = "Please choose a fiscal year.";
			return false;
		}

		decimal? weight = null;
		if (!string.IsNullOrWhiteSpace(WeightText))
		{
			if (!decimal.TryParse(WeightText, NumberStyles.Number, CultureInfo.CurrentCulture, out var parsed) || parsed is <= 0 or > 100)
			{
				error = "Weight must be a number between 0 and 100.";
				return false;
			}

			weight = parsed;
		}

		DateOnly? start = HasStartDate ? DateOnly.FromDateTime(StartDate) : null;
		DateOnly? target = HasTargetDate ? DateOnly.FromDateTime(TargetDate) : null;
		if (start > target)
		{
			error = "The start date can't be after the target date.";
			return false;
		}

		input = new GoalFormInput(
			trimmedTitle,
			NullIfBlank(Description),
			NullIfBlank(ExpectedResult),
			start,
			target,
			weight,
			existing?.DisplayOrder ?? 0);
		return true;
	}

	private static string? NullIfBlank(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

	private sealed record GoalFormInput(
		string Title,
		string? Description,
		string? ExpectedResult,
		DateOnly? StartDate,
		DateOnly? TargetDate,
		decimal? Weight,
		int DisplayOrder)
	{
		public CreateGoalInput ToCreate(int fiscalYearId) =>
			new(fiscalYearId, Title, Description, ExpectedResult, StartDate, TargetDate, Weight, DisplayOrder);

		public UpdateGoalInput ToUpdate() =>
			new(Title, Description, ExpectedResult, StartDate, TargetDate, Weight, DisplayOrder);
	}
}
