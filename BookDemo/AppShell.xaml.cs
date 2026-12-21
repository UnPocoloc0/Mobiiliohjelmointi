using BookDemo.Views;

namespace BookDemo;

public partial class AppShell : Shell
{
	public AppShell(IServiceProvider services)
	{
		InitializeComponent();
		Routing.RegisterRoute(nameof(AddBookPage), typeof(AddBookPage));
		Routing.RegisterRoute(nameof(AboutPage), typeof(AboutPage));

		Items.Add(new ShellContent
		{
			Title = "Kirjat",
				Content = services.GetRequiredService<MainPage>()
		});
	}
}

/*
================================================================================
YLÄTASON KUVAUS
================================================================================
Tiedosto: AppShell.xaml.cs
Tarkoitus: Sovelluksen navigointikuori (Shell). Määrittelee sovelluksen
sisäiset navigointireitit sekä lisää pääsivun (MainPage) sovelluksen
ensimmäiseksi näkymäksi Dependency Injection -palvelun kautta.

================================================================================
PSEUDOKOODI
================================================================================
LUOKKA AppShell (perii Shell):
  KONSTRUKTORI(services):
    kutsu InitializeComponent() (lataa Shellin XAML-rakenteen)
    rekisteröi reitti "AddBookPage" -> AddBookPage
    rekisteröi reitti "AboutPage" -> AboutPage
    lisää Items-kokoelmaan uusi ShellContent:
      Title = "Kirjat"
      Content = hae MainPage IServiceProvider-palvelusta (services)

================================================================================
TARKEMPI KUVAUS
================================================================================
- partial class AppShell : Shell: Luokka on jaettu kahteen osaan; visuaaliset
  Shell-asetukset määritellään AppShell.xaml-tiedostossa ja reititys tässä
  tiedostossa.

- Routing.RegisterRoute(...): Rekisteröi alasivut (AddBookPage, AboutPage)
  Shellin reititystaulukkoon, jotta niille voidaan navigoida myöhemmin
  komennolla Shell.Current.GoToAsync(nameof(AddBookPage)).

- IServiceProvider services: Mahdollistaa MainPage-sivun hakemisen
  Dependency Injection -säiliöstä, jotta sen tarvitsema MainViewModel ja
  BookRepository injektoituvat automaattisesti.

- Items.Add(new ShellContent { ... }): Asettaa MainPage-sivun sovelluksen
  aloitusnäkymäksi otsikolla "Kirjat".
*/