using BookDemo.Views;

namespace BookDemo;

public partial class MainPage : ContentPage
{


	public MainPage()
	{
		InitializeComponent();
	}

	private async void OnAddBookClicked(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync(nameof(AddBookPage));
	}
}

