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

}
