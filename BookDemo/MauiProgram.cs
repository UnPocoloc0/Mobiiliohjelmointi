using Microsoft.Extensions.Logging;
using BookDemo.Services;
using BookDemo.ViewModels;
using BookDemo.Views;


namespace BookDemo;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

#if DEBUG
		builder.Logging.AddDebug();
#endif
		builder.Services.AddSingleton<BookService>();
		builder.Services.AddSingleton<BookRepository>();

		builder.Services.AddTransient<MainViewModel>();
		builder.Services.AddTransient<AddBookViewModel>();
		builder.Services.AddTransient<MainPage>();
		builder.Services.AddTransient<AddBookPage>();

		builder.Services.AddSingleton<AppShell>();
		builder.Services.AddSingleton<App>();

		return builder.Build();
	}
}
