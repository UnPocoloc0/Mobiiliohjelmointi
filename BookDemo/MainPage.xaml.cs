// `using ...Views` tarvitaan, koska AddBookPage sijaitsee Views-kansiossa.
using BookDemo.Views;
// `using ...ViewModels` tuo MainViewModel-luokan tämän tiedoston käyttöön.
using BookDemo.ViewModels;

namespace BookDemo;

public partial class MainPage : ContentPage
{


	public MainPage()
	{

		InitializeComponent();
        /*`BindingContext = new MainViewModel();` määrittää olion, josta MainPagen `{Binding ...}`-lausekkeet
			etsivät tietonsa.*/
        BindingContext = new MainViewModel();
	}

	private async void OnAddBookClicked(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync(nameof(AddBookPage));
	}
}

