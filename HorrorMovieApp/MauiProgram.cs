using HorrorMovieApp.Services;
using HorrorMovieApp.ViewModels;
using HorrorMovieApp.Views;
using Microsoft.Extensions.Logging;

namespace HorrorMovieApp;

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
		builder.Services.AddSingleton<MovieService>();
		builder.Services.AddSingleton<MovieRepository>();
		// Määritellään elinkaari
		builder.Services.AddTransient<AboutPage>();
		builder.Services.AddTransient<AboutViewModel>();

		builder.Services.AddTransient<AddMoviePage>();
		builder.Services.AddTransient<AddMovieViewModel>();

		builder.Services.AddTransient<MainPage>();
		builder.Services.AddSingleton<MainPageViewModel>();

		builder.Services.AddTransient<MovieDetailPage>();
		builder.Services.AddSingleton<MovieDetailViewModel>();

		return builder.Build();
	}
}
