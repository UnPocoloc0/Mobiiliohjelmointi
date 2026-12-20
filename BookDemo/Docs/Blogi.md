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

------------------

Työpaja 2: MVVM-arkkitehtuuri, Data Binding ja Visual Studion metkut

Työpaja 2:ssa siirryttiin staattisista sivuista kohti oikeaa

MVVM-arkkitehtuuria (Model-View-ViewModel) ja otettiin käyttöön

CommunityToolkit.Mvvm-kirjasto. Samalla tuli muutama erinomainen

kantapääoppi sekä Visual Studion asetuksista että XAML-sidonnoista.



Mitä toteutettiin?

------------------

* Malli (Book): Tietorakenne yksittäiselle kirjalle (Title, Author,

  Description).

* ViewModels (MainViewModel & AddBookViewModel): Sivujen logiikka ja

  tila eriytettynä käyttöliittymästä (ObservableObject).

* Sidonnat (BindingContext):

  - MainPage.xaml.cs: BindingContext = new MainViewModel();

  - AddBookPage.xaml.cs: BindingContext = new AddBookViewModel();

  - Oivallus: BindingContext toimii kuin nuottiteline. XAML:n

    {Binding ...}-lausekkeet eivät etsi luokkia projektista, vaan

    lukevat aina sitä ViewModel-oliota, joka sivun BindingContext-

    ominaisuuteen on asetettu.



Tärkeimmät opit (pieni vs. iso alkukirjain)

-------------------------------------------

Aluksi ihmetytti, miksi AddBookViewModel.cs-tiedostossa kentät

kirjoitetaan pienellä (title, author, description), mutta XAML:ssä

niihin sidotaan isolla alkukirjaimella ({Binding Title},

{Binding Author}, {Binding Description}).



Taustalla toimii CommunityToolkit.Mvvm-kirjaston Source Generator:



    [ObservableProperty]

    private string author = string.Empty;



Kääntäessä työkalu generoi näkymättömän partial-luokan, johon se luo

automaattisesti julkisen PascalCase-ominaisuuden (public string Author)

sekä get-, set- ja OnPropertyChanged-logiikan. XAML sitoutuu aina

tähän generoituun julkiseen ominaisuuteen.



Ongelma-ratkaisu -lokikirja

---------------------------

1. CS0103: InitializeComponent does not exist

   Syy: XAML-tiedostossa oli syntaksivirhe (esim. puuttuva />

   <Editor>-tagista), mikä esti MAUI:n lähdekoodigeneraattoria

   luomasta taustaluokkaa.

   Ratkaisu: Tarkista aina ensin .xaml-tiedoston syntaksi ja Error

   List - älä etsi vikaa pelkästään .xaml.cs-tiedostosta.



2. CS0246: AddBookViewModel could not be found

   Syy: Muokatut tiedostot olivat jääneet tallentamatta Visual Studioon.

   dotnet run lukee tiedostot levyltä, ei muistista.

   Ratkaisu: Ota lihasmuistiin Ctrl + Shift + S (Save All) aina ennen

   terminaalikäännöstä.



3. XAML-sidonta ei päivity (Autthor vs. Author)

   Syy: Kirjoitusvirhe {Binding ...}-lausekkeessa rikkoo sidonnan

   hiljaisesti ilman käännösvirhettä.

   Ratkaisu: Tarkista merkki merkiltä, että {Binding ...} vastaa

   [ObservableProperty]-kentästä generoitua PascalCase-nimeä.



4. Visual Studio 2026 terminaalin väriasetukset eivät päivittyneet

   Syy: Unified Settings JSON -tiedostoon jäi yksi ylimääräinen pilkku

   (trailing comma) profiilin loppuun, mikä rikkoi JSON-jäsennyksen

   hiljaa taustalla.

   Ratkaisu: Poista ylimääräinen pilkku ja tarkista, ettei editorissa

   näy punaisia alleviivauksia. ANSI-värikoodeissa heittomerkit (')

   toimivat JSON-escapingin kanssa varmemmin kuin lainausmerkit.

   * Väriprofiilin asentaminen vaatii Visual Studion sulkemisen
   * Valitse editorin teema samaksi kuin asennettu teema -> One Dark Pro Darker (VSCode-tyyppinen teema)



Pikanäppäin- ja työskentelypoimintoja

-------------------------------------

* Välilehtien vaihto VS:ssa: Ctrl + Tab (selauslista) ja Ctrl + -

  (edellinen kohta/tiedosto).

* Kommentointi: Ctrl + K, Ctrl + C (kommentoi) ja Ctrl + K, Ctrl + U

  (poista kommentti).

* Kaikkien tiedostojen tallennus: Ctrl + Shift + S.


## Oman Git-terminaaliprofiilin luonti VS 2026:ssa

Oman terminaalin saa alasvetovalikkoon nopeasti suoraan Visual Studion
asetusten kautta ilman JSON-tiedoston käsin muokkaamista:

1. Avaa terminaalin asetukset (Tools -> Options -> Environment ->
   Terminal tai terminaali-ikkunan hammasrataskuvake).
2. Lisää uusi profiili painamalla +-painiketta (Add).
3. Anna profiilille nimi (esim. "Git") ja varmista, että polku osoittaa
   PowerShelliin. Tallenna OK.

Taustalla Visual Studio tallentaa tämän automaattisesti Unified Settings
-JSON-tiedostoon ("environment.terminal.profiles"). Jos JSON-tiedostoa
silti muokkaa käsin (esim. värejä säätäessä), muista välttää
ylimääräisiä pilkkuja (trailing comma) lohkojen lopussa.


Työpaja 4: Palvelut, asynkroninen lataus ja ActivityIndicator

==============================================================



Työpaja 4:ssä siirrettiin kirjojen lataaminen omaan palveluluokkaan

(BookService) ja toteutettiin asynkroninen lataus (LoadBooksAsync)

tilaviestien ja latausindikaattorin (ActivityIndicator) kera.



Keskeiset käsitteet

-------------------

* Palveluluokka (BookService): Erottaa datan hakemisen ViewModelista.

  MainViewModel kutsuu vain await bookService.LoadBooksAsync().

* Deployaus (Deployment): Ohjelmiston kääntäminen ja siirtäminen

  kehityskoneelta kohdeympäristöön (esim. puhelimeen, emulaattoriin

  tai palvelimelle), tyypillisesti optimoidussa Release-tilassa.

* Latausindikaattori (ActivityIndicator): XAML-komponentti, jonka

  IsRunning- ja IsVisible-ominaisuudet sidotaan IsLoading-tilaan.



Tärkein kantapääoppi: isLoading vs. IsLoading

---------------------------------------------

Sovellus latasi kirjat onnistuneesti ("Ladattu 6 kirjaa"), mutta

ActivityIndicator jäi pyörimään ruudulle ikuisesti.



Syy: finally-lohkossa asetettiin vahingossa yksityisen kentän arvo

pienellä alkukirjaimella (isLoading = false;), eikä

CommunityToolkit.Mvvm:n generoiman julkisen ominaisuuden arvoa isolla

alkukirjaimella (IsLoading = false;).



* isLoading (pienellä): Pelkkä luokan sisäinen muuttuja. Kun sen arvo

  muuttuu, käyttöliittymä ei saa siitä mitään ilmoitusta.

* IsLoading (isolla): Generoitu julkinen ominaisuus, joka laukaisee

  OnPropertyChanged-ilmoituksen ja käskee XAML:n piilottaa

  latausindikaattorin.



    finally

    {

        IsLoading = false; // Oikein: ilmoittaa myös UI:lle!

    }



Muistisääntö: Myös ViewModelin sisällä tulee aina lukea ja muuttaa

isolla alkavaa generoitua ominaisuutta (IsLoading, StatusMessage), ei

koskaan pientä private-kenttää.
