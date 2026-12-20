# Mobiiliohjelmointi (.NET MAUI) – Oppimispäiväkirja

## 1. Ympäristö ja projektirunko komentoriviltä
* **Tavoite:** Yhteinen Solution (`.slnx`) demoprojektille (`BookDemo`)
  sekä tulevalle omalle sovellukselle PowerShell-komentoriviltä käsin.
* **Komennot:**
  * `dotnet --version` ja `dotnet workload list` (.NET 11 + MAUI-tuki).
  * `dotnet new sln -n Mobiiliohjelmointi`
  * `dotnet new maui -n BookDemo -o BookDemo`
  * `dotnet sln add BookDemo/BookDemo.csproj`
* **Ongelma:** Ensimmäisen `git clone` -kloonin jälkeen `README.md` ja
  `.gitignore` eivät näkyneet paikallisesti. Myös `git commit` epäonnistui
  virheellä `cannot lock ref 'HEAD': reference already exists`.
* **Syy:** Repo kloonattiin todennäköisesti ennen GitHubin `Initial commit`:n
  valmistumista, jolloin paikallinen `HEAD` jäi syntymättömään haaraan.
* **Ratkaisu:** Solmussa olleen paikallisen kansion poisto ja puhdas
  `git clone` uudelleen, minkä jälkeen `origin/main` ja kaikki tiedostot
  synkronoituivat oikein.
* **Oivallus:** Tarkista kloonauksen jälkeen aina heti `git status` ja
  `ls -Force`, jotta näet `On branch main` -tilan ja piilotetut tiedostot.

## 2. XAML-esikatselu ja työpöytäkehityksen työkalut
* **Ongelma:** `MainPage.xaml`-tiedostossa ei näkynyt perinteistä staattista
  esikatseluikkunaa (Designer), eikä `dotnet watch` toimi MAUI:ssa.
* **Ratkaisu:** .NET MAUI:ssa esikatselu tehdään ajamalla sovellus suoraan
  Windows-ikkunaan tai oikeaan kehityspuhelimeen (Nothing Phone 3a Pro) ja
  muokkaamalla käyttöliittymää XAML Hot Reloadilla (`Ctrl+S`).
* **Ongelma:** Visual Studio 2026:n automaattinen koodintäydennys (Copilot,
  IntelliCode ja Inlay Hints) häiritsi lihasmuistin treenaamista käsin.
* **Ratkaisu:** Copilot Completions ja IntelliCoden *Show inline completions*
  pois päältä, jolloin perinteinen kevyt `Ctrl+Space`-IntelliSense jäi
  käyttöön.

## 3. Työpaja 1: Rakenne, näkymät ja Shell-navigointi
* **Toteutus:** Korvattiin oletuspohjan laskurisovellus `MainPage`-näkymän
  `Grid`-asettelulla ja tyhjällä `CollectionView`:llä, luotiin `Views/`-
  kansioon `AddBookPage` ja rekisteröitiin reitti `AppShell.xaml.cs`:ään
  (`Routing.RegisterRoute`).
* **Ongelma 1:** `MainPage.xaml.cs` antoi virheen `CS0103: The name
  'InitializeComponent' does not exist in the current context`.
* **Syy 1:** Code-behindista oli poistettu `OnCounterClicked`, mutta XAML:ssä
  oli vielä projektipohjan vanha `CounterBtn`-koodi.
* **Ratkaisu 1:** Korvattiin `MainPage.xaml` kokonaan uudella kirjalistan
  XAML-rakenteella ja varmistettiin `x:Class="BookDemo.MainPage"`.
* **Ongelma 2:** Sama `CS0103`-virhe tuli myös `Views/AddBookPage.xaml.cs`:ssä.
* **Syy 2:** Kun sivu siirrettiin/luotiin `Views`-kansioon, XAML-tiedoston
  `x:Class`-attribuutista puuttui `.Views.`-nimiavaruus.
* **Ratkaisu 2:** Päivitettiin `x:Class="BookDemo.Views.AddBookPage"` ja
  varmistettiin, että C#-luokan `namespace` on `BookDemo.Views;` sekä
  `AddBookPage.xaml`:n *Build Action* on `MauiXaml`.

  ## 4. Ajoikkuna vs. puhelimen esikatselu (Windows & Android)
* **Ongelma:** Luennon esikatselussa näkyi puhelinnäkymä, mutta omalla
  koneella sovellus aukesi Windows-ikkunaan (ja terminaaliin).
* **Syy:** Visual Studion käynnistyskohteena oli `Windows Machine`, joka
  ajaa sovelluksen natiivina Windows-työpöytäsovelluksena Android-
  emulaattorin sijasta.
* **Ratkaisu (kehitysaikainen):** Pidetään `Windows Machine` käytössä
  nopean käynnistyksen takia, mutta vedetään ikkuna kapeaan
  puhelimen kuvasuhteeseen, jolloin `Grid`- ja `VerticalStackLayout`-
  asettelujen skaalautuminen nähdään heti.
* **Ratkaisu (varsinainen mobiilitestaus):** Raskaan emulaattorin
  sijasta lopullinen testaus tehdään suoraan USB-kaapelilla kytketyllä
  **Nothing Phone (3a) Pro** -puhelimella (`Android Local Devices`).
* **Oivallus / muistilista Android-testiin:**
  * Sama `FileSystem.AppDataDirectory` toimii molemmilla alustoilla
    ilman koodimuutoksia.
  * Tarkista puhelimella erikseen Androidin *Takaisin*-painike/ele,
    virtuaalinäppäimistön kanssa skrollaus (`ScrollView`) sekä
    tiedon pysyvyys sovelluksen sulkemisen ja uudelleenkäynnistyksen
    jälkeen.