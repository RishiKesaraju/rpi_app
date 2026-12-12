using RpiApp.ViewModels;

namespace RpiApp.Views;

public partial class GoalsPage : ContentPage
{
	private readonly GoalsViewModel viewModel;

	public GoalsPage(GoalsViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = this.viewModel = viewModel;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		viewModel.RefreshUser();
		await viewModel.LoadCommand.ExecuteAsync(null);
	}
}
