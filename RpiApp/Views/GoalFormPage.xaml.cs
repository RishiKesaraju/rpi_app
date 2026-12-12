using RpiApp.ViewModels;

namespace RpiApp.Views;

public partial class GoalFormPage : ContentPage
{
	public GoalFormPage(GoalFormViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}
