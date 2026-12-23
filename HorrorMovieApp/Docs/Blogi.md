# HorrorMovieApp – Projektin kehityspäiväkirja (Osa 1)

Uusi `.NET MAUI` -projekti, joka rakennetaan `BookDemo`-harjoituksen
rinnalle samaan solutioniin. Tavoitteena on viedä opittu arkkitehtuuri
(MVVM, Repository, DI) uuteen kontekstiin ja lisätä mukaan omia
ominaisuuksia: reaaliaikainen hakusuodatus ja Master–Detail -rakenne.

---

## 1. Kokonaisuuden hallinta ja arkkitehtuuri

* **Ongelma:** Sovelluksen kasvaessa ja tiedostojen lisääntyessä
  kokonaiskuva hämärtyy helposti – ihmisen työmuisti ei riitä pitämään
  kaikkia liikkuvia osia mielessä yhtä aikaa.
* **Ratkaisu:** Otetaan käyttöön zoomaava ajattelumalli.
  * *Makrotasolla (sovellus):* C4-kaavio (Konteksti → Kerrokset → UML).
  * *Mikrotasolla (kooditiedosto):* Kolmitasoinen kommenttilohko
    (Ylätason kuvaus → Pseudokoodi → Tarkempi kuvaus).
  * Sama vakio "muoto" toistuu kaikkialla, mikä vapauttaa energiaa
    itse ongelmanratkaisuun.

## 2. Projektin erottaminen demosta (Omat twistit)

* **Ongelma:** Pelkkä demoprojektin kopioiminen ja kirja-aiheen
  vaihtaminen elokuviin ei vielä syvennä osaamista riittävästi.
* **Ratkaisu:** Suunniteltiin kaksi selkeää toiminnallista laajennusta:
  1. **Reaaliaikainen suodatus:** `SearchText`-haku päänäkymään
     (esim. `"englund"` löytää *Elm Street* -elokuvat lennosta).
  2. **Master–Detail -näkymä:** Päänäkymä toimii kevyenä
     teaser-listana, ja yksittäisen elokuvan tarkemmat tiedot
     avataan erilliseen `MovieDetailPage`-korttinäkymään.

## 3. Projektin luominen samaan Solutioniin

* **Ongelma:** Haluttiin luoda uusi projekti nopeasti ja toistettavasti
  ilman raskasta käyttöliittymässä klikkailua, suoraan `BookDemo`:n
  viereen.
* **Ratkaisu:** Käytettiin komentorivityökaluja solutionin juuressa:
 


  ```powershell
  dotnet new maui -n HorrorMovieApp -o HorrorMovieApp
  dotnet sln add HorrorMovieApp/HorrorMovieApp.csproj
  dotnet add HorrorMovieApp/HorrorMovieApp.csproj package CommunityToolkit.Mvvm
  ```

* Tarkista asennettu paketti:

  ```powershell
  dotnet list HorrorMovieApp/HorrorMovieApp.csproj package
  ```

  # Git-versionhallinta

* Commit kannattaa tehdä ennen pakettien asennusta ja sen jälkeen.
* UI prototyyppien rakentaminen ilman toimivan version rikkomista

```powershell
git checkout -b ui-prototyping
```
  ## 4. Päällekkäinen `.gitignore`

* **Ongelma:** Uusi MAUI-template loi oman pienen `.gitignore`-
  tiedoston projektikansion sisälle, vaikka solutionin juuressa on
  jo GitHubin laaja VisualStudio-`.gitignore`.
* **Ratkaisu:** Git osaa yhdistää molemmat, mutta "Single Source of
  Truth" -periaatteen mukaisesti ylimääräinen alikansion `.gitignore`
  voidaan poistaa, jotta versionhallinnan säännöt pysyvät yhdessä
  paikassa.

## 5. Kansiorakenteen piiloutuminen Visual Studiossa

* **Ongelma:** PowerShellillä luodut tyhjät kansiot (`Models`,
  `Services`, `ViewModels`, `Views`) eivät näkyneet Visual Studion
  Solution Explorerissa, mikä esti tiedostojen lisäämisen niihin
  UI:n kautta.
* **Ratkaisu:** Kytkettiin Solution Explorerin yläpalkista päälle
  **Show All Files** -tila. Tyhjät kansiot ilmestyivät näkyviin
  ääriviivoina, ja muuttuvat pysyviksi heti ensimmäisen tiedoston
  lisäämisen jälkeen.

## 6. View- ja ViewModel-luokkien luominen

* **Ongelma:** `Views`-kansioon lisättävät sivut tarvitsevat sekä
  XAML-ulkoasun että C# code-behind -tiedoston, kun taas `ViewModels`-
  ja `Services`-luokat ovat puhdasta C#-koodia.
* **Ratkaisu:**
  * `Views`-kansioon luotiin sivut **.NET MAUI ContentPage (XAML)**
    -pohjalla (`MovieDetailPage`, `AddMoviePage`, `AboutPage`).
  * `AboutPage` pidetään staattisena, joten sille ei luoda
    ViewModelia.
  * C#-luokat (`MainViewModel`, `AddMovieViewModel`,
    `MovieDetailViewModel`, `MovieRepo`) luotiin komentoriviltä
    komennolla `dotnet new class -n <Nimi>`.
  * *Huomio:* `evaluatedLangVersion`-varoitus komentoriviltä luodessa
    on harmiton ja tiedosto luodaan normaalisti.

## 7. Välivaiheiden karsiminen (`Services`)

* **Ongelma:** `BookDemo`:ssa rakennettiin ensin väliaikaisia
  ratkaisuja ennen varsinaiseen tietovarastoon siirtymistä.
* **Ratkaisu:** Koska arkkitehtuuri on nyt selkeä, siirryttiin suoraan
  yhteiseen `MovieRepo`-tietovarastoon (`ObservableCollection`) ilman
  turhia harjoitteluvälivaiheita.

## 8. Kehitysympäristön visuaalinen hahmottaminen

* **Ongelma:** Usean eri terminaalin (Git, PowerShell, Oma) välillä
  työskennellessä ei aina hahmottanut silmäyksellä, mikä profiili oli
  auki, eikä Visual Studio tarjoa profiilikohtaista taustaväriasetusta
  suoraan käyttöliittymässä.
* **Ratkaisu:** Asetettiin `Oma`-profiilin käynnistysargumentteihin
  ANSI True Color -ohjauskoodi, joka maalaa taustan tutuksi
  PowerShell-tummansiniseksi (`#012456`) ja tekstin pehmeän
  harmaaksi (`#D4D4D4`) ennen `Clear-Host`-komentoa:
  ```powershell
  [Console]::Write([char]27 + '[48;2;1;36;86m' + [char]27 + '[38;2;212;212;212m'); Clear-Host 
  ```

  ## Tiedostojen/ luokkien luonti komentoriviltä

* Tyhjän tiedoston luominen vs. valmis luokkarakenne ja nimiavaruus 
* Nimiavaruus pitää laittaa mukaan määrityksiin, oletuksena tähän tulee projektin juuri 


```powershell
New-Item AddMovieViewModel.cs
dotnet new class -n AddMovieViewModel
dotnet new class -n HorrorMovie --namespace HorrorMovieApp.Models
dotnet new maui-page-xaml -n AddMoviePage --namespace HorrorMovieApp.Views
```

## 9. `InitializeComponent` katosi uudelleennimeämisen jälkeen

* **Ongelma:** Sivun uudelleennimeämisen (`MovieDetail` →
  `MovieDetailPage`) jälkeen konstruktoriin ilmestyi käännösvirhe:
  `The name 'InitializeComponent' does not exist in the current context`.
* **Miksi näin kävi:** Visual Studion Solution Explorerin *Rename*
  käsittelee `.xaml`- ja `.xaml.cs`-tiedostoja ensisijaisesti
  tiedostotasolla eikä aina päivitä molempien luokkanimiä
  samanaikaisesti. Kun XAML:n `x:Class` ja C#-tiedoston
  `partial class` eroavat toisistaan, XAML-generaattori ei osaa
  yhdistää generoimaansa `InitializeComponent()`-metodia uuteen
  luokkaan.
* **Ratkaisu:**
  1. Tarkistettiin ja synkronoitiin nimi ja `namespace` molempiin:
     * `MovieDetailPage.xaml`: `x:Class="HorrorMovieApp.Views.MovieDetailPage"`
     * `MovieDetailPage.xaml.cs`: `public partial class MovieDetailPage`
  2. Ajettiin **Build → Clean Solution** ja **Build → Rebuild
     Solution**, jotta vanhat generoidut `.g.cs`-välimuistitiedostot
     siivoutuivat ja kääntäjä loi linkin uudelleen.

# Etsiminen mistä tahansa
ctrl + shift + f

## 10. Mykkänä pysyneet navigointinapit ja harhapolut

* **Ongelma:** Navigointi sivuille ja takaisin (`CancelCommand`) ei
  reagoinut ollenkaan nappien painalluksiin. Lisäksi yksi siirtymä
  vei väärälle sivulle (`AboutPage`), vaikka metodin nimi oli
  `GoToAddMoviePageAsync`.
* **Miksi näin kävi:**
  1. Useammasta `.xaml.cs`-tiedostosta oli unohtunut injisoidun
     ViewModelin kytkentä (`BindingContext = viewModel;`), jolloin
     XAML:n sidonnat eivät löytäneet komentoja.
  2. Osasta ViewModel-luokista puuttui `partial`-määre, jota
     `CommunityToolkit.Mvvm`:n lähdekoodigeneraattori vaatii
     `*Command`-ominaisuuksien luomiseen taustalla.
  3. Kopiointi–liittäminen jätti `GoToAddMoviePageAsync`-metodin
     sisälle väärän reittikohteen (`nameof(AboutPage)`).
* **Ratkaisu:**
  1. Lisättiin puuttuvat `partial`-määreet ViewModel-luokkiin.
  2. Injisoitiin ViewModel ja asetettiin `BindingContext` jokaisen
     sivun konstruktorissa.
  3. Korjattiin `GoToAddMoviePageAsync`-metodin kohdereitti oikeaksi:
     ```csharp
     [RelayCommand]
     private async Task GoToAddMoviePageAsync()
     {
         await Shell.Current.GoToAsync(nameof(AddMoviePage));
     }
     ```
* **Tulos:** "Kävelevä luuranko" toimii – kaikkiin tyhjiin sivuihin
  pääsee navigoimaan ja palaamaan takaisin oman napin kautta.

# Pikakomennot
* XAML jiiriin ctrl + k ja ctrl + d 

## 11. JSON-datan lataus ja näkymättömät elokuvat

* **Ongelma:** Elokuvien `movies.json`-latausputki (`MovieService`
  → `MovieRepository` → `MainPageViewModel` → `CollectionView`)
  saatiin kääntymään ilman virheitä, mutta päänäkymän lista pysyi
  tyhjänä. Aluksi ruudulla näkyi `EmptyView`-teksti ("Ei elokuvia
  saatavilla"), ja myöhemmin jopa se katosi ilman yhtään elokuvaa.
  Lisäksi välillä vastaan tuli XAML-virhe `Multiple child elements
  in DataTemplate` sekä puuttuva `</CollectionView>`-sulkutagi.
* **Miksi näin kävi:**
  1. `MovieService.GetMoviesAsync()` oli aluksi `private`, joten
     repository ei voinut kutsua sitä.
  2. `MovieRepository.LoadAsync()`-metodissa `if (IsLoaded)`-lohkon
     aaltosulku jäi liian alas, minkä takia latauskoodi jäi
     `return;`-lauseen taakse ajamatta.
  3. `MainPageViewModel.LoadMoviesAsync()` oli `private`, joten
     `MainPage.xaml.cs`:n `OnAppearing()` ei päässyt käynnistämään
     latausta.
  4. Ratkaiseva syy tyhjiin riveihin oli `HorrorMovie`-datamallissa:
     luokassa ei ollut julkisia (`public`) `{ get; set; }`
     -ominaisuuksia. `JsonSerializer` loi kyllä 15 tyhjää oliota
     (mistä syystä `EmptyView` katosi!), mutta ei voinut täyttää
     arvoja eikä XAML:n `{Binding}` nähnyt kenttiä.
  5. `MainPage.xaml`:ssä `</CollectionView>`-sulkutagi oli
     puuttunut ja myöhemmin tallentamattomat muutokset aiheuttivat
     `DataTemplate`- ja `InitializeComponent`-virheitä.
* **Ratkaisu:**
  1. Muutettiin `MovieService.GetMoviesAsync()` ja
     `MainPageViewModel.LoadMoviesAsync()` julkisiksi (`public`).
  2. Korjattiin `if (IsLoaded)`-lohkon sulku `MovieRepository`:ssä
     ja kutsuttiin latausta `MainPage.xaml.cs`:n `OnAppearing()`
     -metodista.
  3. Lisättiin `public`-määre ja `{ get; set; }` kaikkiin
     `HorrorMovie`-mallin ominaisuuksiin.
  4. Siistittiin `MainPage.xaml`:n rakenne (`</CollectionView>` ja
     yksi `<VerticalStackLayout>` `<DataTemplate>`:n sisään).
     Visual Studion `Ctrl + K, Ctrl + D` auttoi pitämään XAML:n
     sisennykset kurissa.
* **Tulos:** Kaikki 15 elokuvaa latautuvat `movies.json`-tiedostosta
  ja piirtyvät päänäkymän `CollectionView`-listaan (otsikko, ohjaaja
  ja valmistumisvuosi).