using Microsoft.Extensions.DependencyInjection;

namespace BookDemo;

public partial class App : Application
{
	public App(AppShell appShell)
	{
		InitializeComponent();

		MainPage = appShell;
	}

}

/*
================================================================================
YLÄTASON KUVAUS
================================================================================
Tiedosto: App.xaml.cs
Tarkoitus: Sovelluksen aloituspiste ja juuriluokka (.NET MAUI Application).
Alustaa sovelluksen yhteiset resurssit ja asettaa AppShell-olion sovelluksen
päänäkymäksi, joka hallitsee kaikkien sivujen välistä navigointia.

================================================================================
PSEUDOKOODI
================================================================================
LUOKKA App (perii Application):
  KONSTRUKTORI(appShell):
    kutsu InitializeComponent() (lataa sovelluksen XAML-resurssit ja tyylit)
    aseta MainPage = appShell

================================================================================
TARKEMPI KUVAUS
================================================================================
- partial class App : Application: Luokka on jaettu kahteen osaan; sovelluksen
  laajuiset tyylit ja resurssit määritellään App.xaml-tiedostossa ja käynnistys
  tässä tiedostossa.

- App(AppShell appShell): Saa AppShell-instanssin konstruktorin kautta
  (Dependency Injection), joka on rekisteröity MauiProgram.cs-tiedostossa.

- InitializeComponent(): Lataa App.xaml-tiedoston resurssisanakirjat (värit,
  tyylit) käyttöön koko sovellukselle.

- MainPage = appShell: Määrittää AppShellin sovelluksen juuri-ikkunaksi. Näin
  Shell-navigointi (reitit, sivujen väliset siirtymät) toimii heti
  käynnistyksestä alkaen.
*/