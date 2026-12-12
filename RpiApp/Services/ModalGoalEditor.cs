using Microsoft.Maui.Controls.PlatformConfiguration;
using Microsoft.Maui.Controls.PlatformConfiguration.iOSSpecific;
using RpiApp.Models;
using RpiApp.ViewModels;
using RpiApp.Views;

namespace RpiApp.Services;

/// <summary>Shows the goal form as a modal sheet and completes when it is saved or dismissed.</summary>
public sealed class ModalGoalEditor(IServiceProvider services) : IGoalEditor
{
	public async Task<bool> EditAsync(GoalItem? goal)
	{
		var page = services.GetRequiredService<GoalFormPage>();
		var viewModel = (GoalFormViewModel)page.BindingContext;
		var completion = new TaskCompletionSource<bool>();

		viewModel.Closed += saved => completion.TrySetResult(saved);
		page.Disappearing += (_, _) => completion.TrySetResult(false); // sheet swiped down
		page.On<iOS>().SetModalPresentationStyle(UIModalPresentationStyle.PageSheet);

		_ = viewModel.InitializeAsync(goal);
		var navigation = Shell.Current.Navigation;
		await navigation.PushModalAsync(page);

		var saved = await completion.Task;
		if (navigation.ModalStack.Contains(page))
			await navigation.PopModalAsync();

		return saved;
	}
}
