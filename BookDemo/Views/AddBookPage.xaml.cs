using BookDemo.ViewModels;

namespace BookDemo.Views;

public partial class AddBookPage : ContentPage
{
	public AddBookPage(AddBookViewModel viewModel)
	{
		InitializeComponent();

		//BindingContext = new AddBookViewModel();
		BindingContext = viewModel;
	}
}