namespace BookDemo.Views;

public partial class AboutPage : ContentPage
{
	public AboutPage()
	{
		InitializeComponent();
	}
}

/*
================================================================================
YLÄTASON KUVAUS
================================================================================
Tiedosto: Views/AboutPage.xaml.cs
Tarkoitus: Tietoja-sivun taustakoodi (code-behind). Vastaa pelkästään sivun
visuaalisen rakenteen alustamisesta, sillä sivu ei tarvitse omaa
ViewModel-luokkaa tai dynaamista sovelluslogiikkaa.

================================================================================
PSEUDOKOODI
================================================================================
LUOKKA AboutPage (perii ContentPage):
  KONSTRUKTORI():
    kutsu InitializeComponent() (lataa ja rakentaa XAML-näkymän)

================================================================================
TARKEMPI KUVAUS
================================================================================
- partial class AboutPage : ContentPage: Luokka on jaettu kahteen osaan;
  sivun staattinen sisältö määritellään AboutPage.xaml-tiedostossa ja alustus
  tässä tiedostossa.

- AboutPage(): Parametriton konstruktori. Koska sivu ei käytä jaettua dataa
  eikä erillistä ViewModelia, se ei tarvitse riippuvuuksien injektointia
  (Dependency Injection).

- InitializeComponent(): Rakentaa XAML-tiedostossa määritellyt komponentit
  käyttöön.
*/