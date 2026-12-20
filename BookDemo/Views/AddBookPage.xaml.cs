using BookDemo.ViewModels;

namespace BookDemo.Views;

public partial class AddBookPage : ContentPage
{
	public AddBookPage()
	{
		InitializeComponent();

		BindingContext = new AddBookViewModel();
	}
}