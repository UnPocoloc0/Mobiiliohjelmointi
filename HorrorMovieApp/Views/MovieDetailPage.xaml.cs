using HorrorMovieApp.ViewModels;

namespace HorrorMovieApp.Views;

public partial class MovieDetailPage : ContentPage
{
	public MovieDetailPage(MovieDetailViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}