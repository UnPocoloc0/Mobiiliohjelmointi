using BookDemo.ViewModels;

namespace BookDemo.Views;

public partial class AddBookPage : ContentPage
{
	public AddBookPage(AddBookViewModel viewModel)
	{
		InitializeComponent();


		BindingContext = viewModel;
	}
}

/*
================================================================================
YLÄTASON KUVAUS
================================================================================
Tiedosto: Views/AddBookPage.xaml.cs
Tarkoitus: Uuden kirjan lisäämissivun taustakoodi (code-behind). Luo sivun
käyttöliittymäkomponentit ja kytkee sivun oikeaan ViewModel-luokkaan
(AddBookViewModel), jotta XAML-sidonnat ja komennot toimivat.

================================================================================
PSEUDOKOODI
================================================================================
LUOKKA AddBookPage (perii ContentPage):
  KONSTRUKTORI(viewModel):
    kutsu InitializeComponent() (lataa ja rakentaa XAML-näkymän)
    aseta BindingContext = viewModel

================================================================================
TARKEMPI KUVAUS
================================================================================
- partial class AddBookPage : ContentPage: Luokka on jaettu kahteen osaan;
  visuaalinen rakenne määritellään AddBookPage.xaml-tiedostossa ja alustus
  tässä tiedostossa.

- AddBookPage(AddBookViewModel viewModel): Saa tarvittavan ViewModelin
  konstruktorin kautta (Dependency Injection). Näin näkymän ei tarvitse itse
  luoda ViewModelia tai tietää sen riippuvuuksista (kuten BookRepositorysta).

- InitializeComponent(): Rakentaa XAML-tiedostossa määritellyt komponentit
  käyttöön.

- BindingContext = viewModel: Asettaa sivun sidontayhteyden. Kaikki XAML-sivun
  {Binding ...} -viittaukset (esim. Title, Author, SaveCommand) ohjautuvat
  tähän AddBookViewModel-instanssiin.
*/