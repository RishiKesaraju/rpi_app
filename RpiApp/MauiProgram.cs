using Microsoft.Extensions.Logging;
using RpiApp.Services;
using RpiApp.ViewModels;
using RpiApp.Views;

namespace RpiApp;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("IBMPlexSans-Regular.ttf", "PlexRegular");
				fonts.AddFont("IBMPlexSans-Medium.ttf", "PlexMedium");
			});

#if IOS
		// Our fields draw their own rounded frame, so drop the native iOS text-field border.
		Microsoft.Maui.Handlers.EntryHandler.Mapper.AppendToMapping("NoBorder", (handler, _) => handler.PlatformView.BorderStyle = UIKit.UITextBorderStyle.None);
		Microsoft.Maui.Handlers.PickerHandler.Mapper.AppendToMapping("NoBorder", (handler, _) => handler.PlatformView.BorderStyle = UIKit.UITextBorderStyle.None);
		Microsoft.Maui.Handlers.DatePickerHandler.Mapper.AppendToMapping("NoBorder", (handler, _) => handler.PlatformView.BorderStyle = UIKit.UITextBorderStyle.None);
#endif

		var apiSettings = new ApiSettings { BaseAddress = new Uri("http://localhost:5231/") };
		builder.Services.AddSingleton(apiSettings);
		builder.Services.AddTransient<UserIdHandler>();
		builder.Services
			.AddHttpClient<IRpiApiClient, RpiApiClient>(client => client.BaseAddress = apiSettings.BaseAddress)
			.AddHttpMessageHandler<UserIdHandler>();
		builder.Services.AddSingleton<ISessionService, SessionService>();
		builder.Services.AddSingleton<INavigationService, ShellNavigationService>();
		builder.Services.AddSingleton<IDialogService, ShellDialogService>();
		builder.Services.AddSingleton<IGoalEditor, ModalGoalEditor>();

		builder.Services.AddTransient<LoginViewModel>();
		builder.Services.AddTransient<GoalsViewModel>();
		builder.Services.AddTransient<GoalFormViewModel>();
		builder.Services.AddTransient<LoginPage>();
		builder.Services.AddTransient<GoalsPage>();
		builder.Services.AddTransient<GoalFormPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
