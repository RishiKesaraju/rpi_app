using RpiApp.ViewModels;

namespace RpiApp.Views;

public partial class LoginPage : ContentPage
{
	private readonly LoginViewModel viewModel;

	public LoginPage(LoginViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = this.viewModel = viewModel;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		await viewModel.LoadCommand.ExecuteAsync(null);
	}
}
