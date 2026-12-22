using HorrorMovieApp.Views;

namespace HorrorMovieApp;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
		// Reittien rekisteröinti
		Routing.RegisterRoute(nameof(AboutPage), typeof(AboutPage));
		Routing.RegisterRoute(nameof(AddMoviePage), typeof(AddMoviePage));
		Routing.RegisterRoute(nameof(MovieDetailPage), typeof(MovieDetailPage));
	}
}
