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


/*
 Sammuta GitHub Copilotin automaattiset koodiehdotukset (nopein tapa)
Klikkaa Visual Studion oikeassa yläkulmassa olevaa GitHub Copilot -kuvaketta (tai ikkunan alareunan tilapalkin Copilot-kuvaketta) ja valitse Disable Completions (tai Enable Completions -valinnan ruksi pois) joko globaalisti tai vain C#/XAML-tiedostoille.
Varmistus: Harmaa automaattinen koodin jatkoeksti ei enää ilmesty kesken kirjoittamisen.

Kytke pois koko rivin IntelliCode-ennustukset
Avaa ylävalikosta Tools → Options → IntelliCode → General (tai kirjoita Options-ikkunan hakukenttään Whole line). Ota ruksi pois kohdasta Show inline completions / Automatically generate code completions ja paina OK.
Varmistus: Kirjoittaessasi C#-koodia rivin loppuun ei enää ilmesty koko rivin automaattisia täydennysehdotuksia.

Hillitse XAML- ja C#-rivinsisäisiä vihjeitä (Inlay Hints)
Jos myös parametrien nimet ja tyyppivihjeet koodin välissä tuntuvat häiritseviltä, mene Tools → Options → Text Editor → C# → Advanced ja ota ruksi pois kohdasta Display inline parameter name hints / Display inline type hints.
Varmistus: Koodirivit muuttuvat puhtaammiksi ilman ylimääräisiä upotettuja tyyppi- tai parametrilappuja.

Pidä perinteinen IntelliSense vain tarvittaessa
Jos haluat rauhassa kirjoittaa ilman, että ehdotuslista edes ponnahtaa esiin itsekseen, mene Tools → Options → Text Editor → All Languages → General ja poista ruksi kohdasta Auto list members. Saat listan silti aina halutessasi esiin näppäinyhdistelmällä Ctrl + Space.
Varmistus: Ehdotuslista ei avaudu automaattisesti kirjoittaessasi, mutta avautuu heti painaessasi Ctrl + Space.
 */