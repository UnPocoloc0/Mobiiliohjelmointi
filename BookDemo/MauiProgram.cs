using Microsoft.Extensions.Logging;
using BookDemo.Services;
using BookDemo.ViewModels;
using BookDemo.Views;


namespace BookDemo;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

#if DEBUG
		builder.Logging.AddDebug();
#endif
		builder.Services.AddSingleton<BookService>();
		builder.Services.AddSingleton<BookRepository>();

		builder.Services.AddTransient<MainViewModel>();
		builder.Services.AddTransient<AddBookViewModel>();

		builder.Services.AddTransient<MainPage>();
		builder.Services.AddTransient<AddBookPage>();
		builder.Services.AddSingleton<AppShell>();
		builder.Services.AddSingleton<App>();

		return builder.Build();
	}
}


/*
================================================================================
YLÄTASON KUVAUS
================================================================================
Tiedosto: MauiProgram.cs
Tarkoitus: Sovelluksen varsinainen käynnistyspiste (Bootstrap) ja
riippuvuuksien hallinnan (Dependency Injection) keskus. Rakentaa MauiApp-olion,
rekisteröi fontit, virheenkorjauslokin sekä kaikki sovelluksen palvelut,
ViewModelit ja sivut oikeilla elinkaarilla (Singleton vs. Transient).

================================================================================
PSEUDOKOODI
================================================================================
STAATTINEN LUOKKA MauiProgram:
  FUNKTIO CreateMauiApp():
    luo builder = MauiApp.CreateBuilder()
    määritä juurisovellukseksi App (.UseMauiApp<App>())
    rekisteröi fontit (OpenSansRegular, OpenSansSemibold)

    JOS DEBUG-tila:
      lisää Debug-lokitus (builder.Logging.AddDebug())

    rekisteröi palvelut ja juuriluokat (Singleton - yksi yhteinen instanssi):
      BookService, BookRepository, AppShell, App

    rekisteröi sivut ja ViewModelit (Transient - uusi instanssi tarvittaessa):
      MainViewModel, AddBookViewModel, MainPage, AddBookPage

    PALAUTA builder.Build()

================================================================================
TARKEMPI KUVAUS
================================================================================
- UseMauiApp<App>(): Kytkee App-luokan sovelluksen pääentry-pisteeksi.

- ConfigureFonts(...): Ottaa OpenSans-fontit käyttöön alustariippumattomasti.

- #if DEBUG / AddDebug(): Aktivoi debug-lokituksen vain kehitysaikana, ei
  julkaisuversiossa (Release).

- AddSingleton<T>(): Luo koko sovelluksen eliniäksi vain yhden jaetun olion.
  - BookService & BookRepository: Yksi yhteinen tietovarasto ja tiedostopalvelu
    takaavat, että kaikki sivut näkevät saman kirjalistan (Single Source of
    Truth).

  - AppShell & App: Sovelluksen runko-oliot.

- AddTransient<T>(): Luo aina uuden olion, kun sitä pyydetään.

  - MainViewModel, AddBookViewModel, MainPage, AddBookPage: Sivut ja niiden
    ViewModelit luodaan puhtaalta pöydältä tarpeen mukaan.

- builder.Build(): Kokoaa ja palauttaa valmiin MauiApp-instanssin ajettavaksi.
*/