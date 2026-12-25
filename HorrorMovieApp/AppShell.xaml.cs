using HorrorMovieApp.Views;

namespace HorrorMovieApp;

public partial class AppShell : Shell
{
	/// <summary>
	/// Reittien rekisteröinti
	/// </summary>
	public AppShell()
	{
		InitializeComponent();
		Routing.RegisterRoute(nameof(AboutPage), typeof(AboutPage));
		Routing.RegisterRoute(nameof(AddMoviePage), typeof(AddMoviePage));
		Routing.RegisterRoute(nameof(MovieDetailPage), typeof(MovieDetailPage));
	}
}
