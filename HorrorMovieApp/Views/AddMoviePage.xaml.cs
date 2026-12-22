using HorrorMovieApp.ViewModels;

namespace HorrorMovieApp.Views;

public partial class AddMoviePage : ContentPage
{
	public AddMoviePage(AddMovieViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}