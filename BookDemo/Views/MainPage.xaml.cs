// `using ...ViewModels` tuo MainViewModel-luokan tämän tiedoston käyttöön.
using BookDemo.ViewModels;

namespace BookDemo;

public partial class MainPage : ContentPage
{
	private readonly MainViewModel viewModel;

	public MainPage(MainViewModel viewModel)
	{

		InitializeComponent();
		

		this.viewModel = viewModel; 
		BindingContext = viewModel;

	}
    protected override void OnAppearing()
    {
        base.OnAppearing();

	
		viewModel.LoadBooksCommand.Execute(null);
    }

}
/*
================================================================================
YLÄTASON KUVAUS
================================================================================
Tiedosto: MainPage.xaml.cs
Tarkoitus: Pääsivun (kirjalistan) taustakoodi (code-behind). Luo sivun
käyttöliittymäkomponentit, kytkee sivun MainViewModel-luokkaan ja käynnistää
kirjalistan latauksen automaattisesti, kun sivu tulee näkyviin.

================================================================================
PSEUDOKOODI
================================================================================
LUOKKA MainPage (perii ContentPage):
  KENTÄT:
    viewModel (yksityinen viite MainViewModel-luokkaan)

  KONSTRUKTORI(viewModel):
    kutsu InitializeComponent() (lataa ja rakentaa XAML-näkymän)
    tallenna saatu viewModel omaan kenttään
    aseta BindingContext = viewModel

  FUNKTIO OnAppearing() (ylikirjoitettu elinkaarimetodi):
    kutsu base.OnAppearing()
    suorita viewModel.LoadBooksCommand.Execute(null)

================================================================================
TARKEMPI KUVAUS
================================================================================
- partial class MainPage : ContentPage: Luokka on jaettu kahteen osaan;
  visuaalinen rakenne määritellään MainPage.xaml-tiedostossa ja alustus sekä
  elinkaaren hallinta tässä tiedostossa.

- private readonly MainViewModel viewModel: Säilyttää viitteen ViewModeliin,
  jotta sitä voidaan kutsua sivun elinkaarimetodeista (kuten OnAppearing).

- MainPage(MainViewModel viewModel): Saa ViewModelin konstruktorin kautta
  (Dependency Injection). Näin näkymän ei tarvitse itse luoda ViewModelia tai
  tietää sen riippuvuuksista.

- BindingContext = viewModel: Asettaa sivun sidontayhteyden, jotta kaikki
  XAML-sivun {Binding ...} -viittaukset ohjautuvat MainViewModeliin.

- OnAppearing(): .NET MAUI kutsuu tätä metodia aina, kun sivu avautuu tai
  sille palataan takaisin. LoadBooksCommand.Execute(null) käynnistää kirjojen
  latauksen automaattisesti (BookRepositoryn IsLoaded-tarkistus estää turhat
  uudelleenlataukset levyltä).
*/