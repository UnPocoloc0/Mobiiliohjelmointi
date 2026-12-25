# HorrorMovieApp – Projektin kehityspäiväkirja 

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

  Kun työkalut lakkaavat tappelemasta vastaan: ui-prototyping, Shell-navigointi ja CRUD

Pitkän taistelun jälkeen HorrorMovieApp-projektissa koitti se hetki, jota jokainen kehittäjä odottaa:
käyttöliittymän rakentamisessa alkoi vihdoin olla järkeä. Kun raskain kitka saatiin raivattua pois tieltä, sovelluskehityksestä tuli sujuvaa, melkein käsin kosketeltavaa rakentamista.

Tässä katsaus siihen, mitä ui-prototyping-haarassa saatiin aikaan ennen mergeä päähaaraan (main).

1. "Macmainen" työnkulku Windowsilla: Hot Reload + PowerToys

Isoin yksittäinen oivallus tässä vaiheessa oli Hot Reloadin (<MauiXamlHotReload>Runtime</MauiXamlHotReload>) ja Windowsin ikkunahallinnan (puhelimen mittoihin rajattu 412x915 -ikkuna + PowerToys) yhdistäminen.

Kun muutoksen näkee silmänräpäyksessä ilman jatkuvaa uudelleenkäännöstä, 
työnkulku alkaa muistuttaa macOS:n Xcode Previews -kokemusta. Energia ei enää kulu odotteluun, 
vaan itse käyttöliittymän ja logiikan hiomiseen.

2. XAML- ja InitializeComponent-kompastuskivet

Matkan varrella törmättiin tuttuun .NET MAUI -virheeseen:

CS0103: The name 'InitializeComponent' does not exist in the current context

Tällä kertaa syylliseksi paljastuivat pienet, mutta kriittiset yksityiskohdat AppShell.xaml-tiedostossa:

Puuttuva sulkutagi </Shell> esti XML-jäsennintä generoimasta InitializeComponent()-metodia.

local:MainPage osoitti väärään nimiavaruuteen, kun sivun piti olla views:MainPage (HorrorMovieApp.Views).

Hyvä muistisääntö jatkoon: jos InitializeComponent katoaa, syy löytyy lähes aina jostain toisesta XAML-syntaksivirheestä tai nimiavaruudesta.

3. Master–Detail-navigointi ja GoToAsync

Päälistan käyttöliittymää selkeytettiin luopumalla erillisistä muokkaus- ja poistonapeista jokaisen rivin kohdalla. 
Kun koko elokuvarivi on napautettava (Master–Detail-malli), pääsivu pysyy puhtaana ja siistinä.

Navigointi päälistalta yksityiskohtasivulle (MovieDetailPage) toteutettiin MAUI:n sisäänrakennetulla Shell.Current
.GoToAsync-metodilla:

await Shell.Current.GoToAsync(nameof(MovieDetailPage), new Dictionary<string, object>
{
    { "Movie", movie }
});


Kulissien takana Shell etsii AppShell.xaml.cs:ään rekisteröidyn reitin, luo sivun ja sen ViewModelin DI:n kautta, 
ja [QueryProperty(nameof(Movie), "Movie")]-attribuutti purkaa Dictionary-kuoresta valitun elokuvan suoraan MovieDetailViewModel.Movie-ominaisuuteen.

4. C4-zoomaus ja CRUD-logiikka (MovieDetailPage)

MovieDetailPage on koko sovelluksen toiminnallinen ydin, sillä se hoitaa tietojen katselun (Read),
muokkauksen (Update) ja poiston (Delete). Sivu rakennettiin toiminnallisuus edellä C4-mallin mukaisesti:
ensin isot vastuut (View ↔ ViewModel ↔ Repository) ja sitten vasta koodin yksityiskohdat.

UpdateAsync — Clarity over cleverness

C#:n tavallisessa listassa tai ObservableCollection-kokoelmassa ei ole valmista .Update()-metodia. 
Sen sijaan, että olisimme ketjuttaneet LINQ-lausekkeita, MovieRepository.UpdateAsync kirjoitettiin mahdollisimman luettavasti perinteisellä for-silmukalla:

public async Task UpdateAsync(HorrorMovie updatedMovie)
{
    for (int i = 0; i < Movies.Count; i++)
    {
        HorrorMovie currentMovie = Movies[i];

        if (currentMovie.Id == updatedMovie.Id)
        {
            Movies[i] = updatedMovie;
            await SaveAsync();
            return;
        }
    }
}


Kiinteät napit Grid-asettelulla

Kun lomakkeeseen lisättiin kaikki elokuvan kentät (nimi, ohjaaja, vuosi, alagenre, näyttelijät, kuvaus, pituus, pelkokerroin), 
Tallenna- ja Poista-painikkeet jäivät ScrollView:n alareunan alle piiloon.

Ongelma ratkaistiin käärimällä sivu kaksiriviseen Grid-elementtiin (RowDefinitions="*, Auto"):

Yläosa (*): vieritettävä ScrollView lomakekentille.

Alaosa (Auto): aina näkyvissä olevat toimintopainikkeet (Tallenna muutokset, Poista elokuva vahvistusdialogilla ja Peruuta).

5. Git-siivous ja merge päähaaraan

Ennen mergeä versionhallinnasta siivottiin omat muistiinpanot (HorrorMovieApp/Docs/Leikepoyta.txt), 
jotka olivat ehtineet seurantaan ennen .gitignore-sääntöä:

git rm --cached -f HorrorMovieApp/Docs/Leikepoyta.txt


Lopuksi ui-prototyping-haara yhdistettiin päähaaraan (main). Pienet merge-konfliktit ratkaistiin valitsemalla Accept Incoming Change,
jotta kaikki uudet toimivat muutokset saatiin turvallisesti päähaaraan.

# HorrorMovieApp – Pysyvä tallennus, kokonainen CRUD ja About-näkymän viimeistely

Edellisessä osassa saatiin `MovieDetailPage` ja kehitysympäristö (Hot Reload + ikkunahallinta) rullaamaan sujuvasti. Tässä vaiheessa otettiin seuraava iso harppaus: saatiin koko **CRUD-ketju** toimimaan päästä päähän, ymmärrettiin pysyvän JSON-tallennuksen toimintaperiaate ja viimeisteltiin sovellukseen oma `AboutPage`.

---

## 1. Staattinen siementiedosto vs. elävä tallennustila

Kun `MovieService`-luokka päivitettiin pysyvään tallennukseen, vastaan tuli kiinnostava ja opettavainen havainto: vaikka elokuvia muokattiin tai poistettiin ja muutokset pysyivät tallessa uudelleenkäynnistysten välillä, projektikansiossa oleva `movies.json` säilyi täysin muuttumattomana.

Syy on mobiilialustojen arkkitehtuurissa: sovelluksessa on käytännössä **kaksi eri `movies.json`-tiedostoa**:

* **Staattinen tiedosto (`Resources/Raw/movies.json`):** Asennuspaketin mukana kulkeva lukutilan *siementiedosto* (seed data), eli sovelluksen "tehdasasetukset". Sovellus lukee tämän vain kerran.
* **Elävä tiedosto (`FileSystem.AppDataDirectory/movies.json`):** Käyttöjärjestelmän sovellukselle varaama oma tallennustila. Ensimmäisellä käynnistyksellä siementiedosto kopioidaan tänne, ja sen jälkeen kaikki lisäykset, muokkaukset ja poistot kirjoitetaan yksinomaan tähän elävään kopioon.

Samalla vastuunjako pysyi puhtaana: `MovieService` hoitaa pelkän levy-I/O:n ja `MovieRepository` huolehtii muistissa olevasta `ObservableCollection`-listasta sekä kutsuu tallennusta jokaisen muutoksen jälkeen.

---

## 2. Koko CRUD-ketju ja XAML-rakenteen uudelleenkäyttö

Pääsivulle (`MainPage.xaml`) lisättiin alalaitaan kiinteä **Lisää elokuva** -painike. Samalla kerrattiin tärkeä `Grid`-asettelun nyrkkisääntö:
* Yläosaan vieritettävä sisältö ja alaosaan kiinteä painike saadaan määrittämällä **`RowDefinitions="*, Auto"`**.
* `Grid.Row`-attribuutti toimii vain silloin, kun elementti on suoraan `<Grid>`-tagin lapsena, ei `VerticalStackLayout`:n sisällä.

Uuden elokuvan lisäysnäkymä (`AddMoviePage`) saatiin rakennettua nopeasti kierrättämällä jo valmista `MovieDetailPage`-pohjaa – riitti, että poisto-painike otettiin pois ja sivu kytkettiin uuteen `AddMovieViewModel`-luokkaan.

`AddMovieViewModel`:in kohdalla tuli pari hyvää muistutusta:
* **Ei `[QueryProperty]`-attribuuttia**, koska lisäysnäkymään ei tuoda olemassa olevaa elokuvaa listalta, vaan alustetaan tyhjä `new HorrorMovie()`.
* **Hot Reloadin rajat:** C#-rakenteiden, DI-rekisteröintien tai MVVM-attribuuttien muokkaamisen jälkeen Hot Reload ei aina päivitä lähdekoodigeneraattoreita puhtaasti lennossa. Lopulta puhdas pysäytys ja uudelleenkäännös (`F5`) herätti koko `SaveCommand`-ketjun henkiin.

Testidatana toimi suomalainen kulttiklassikko *Kuutamosonaatti 2: Kadunlakaisijat* (Olli Soinio, 1991), jolla varmistettiin sekä lisäys, takaisin navigointi että ääkkösten säilyminen JSON-tallennuksessa.

---

## 3. AboutPage, StringFormat ja asettelun hiominen

Viimeisenä lisäyksenä toteutettiin sovelluksen tiedot näyttävä `AboutPage` omalla `AboutViewModel`:illaan, jossa versionumero luetaan suoraan sovelluksen metadatoista (`AppInfo.Current.VersionString`).

XAML:n puolella vastaan tuli pari näppärää yksityiskohtaa:
* **Merkkijonojen yhdistäminen:** XAML:ssa ei voi ketjuttaa tekstiä ja `{Binding}`-lauseketta `+`-operaattorilla. Siistein ratkaisu on käyttää **`StringFormat`**-ominaisuutta suoraan sidonnassa:
  ```xml
  <Label Text="{Binding VersionNumber, StringFormat='Versio: {0}'}"/>


  # HorrorMovieApp – Pysyvä tallennus, kokonainen CRUD, suodatus ja projektin niputus

Tässä blogikirjoituksessa käydään läpi `HorrorMovieApp` (.NET MAUI + MVVM) -sovelluksen loppuvaiheet: miten pysyvä JSON-tallennus toimii, miten koko **CRUD-ketju** saatiin valmiiksi, kuinka `AboutPage` ja reaaliaikainen `SearchBar`-suodatus toteutettiin *Clarity over Cleverness* -periaatteella sekä miten Git-haarat tarkistettiin ennen yhdistämistä `main`-haaraan.

---

## 1. Staattinen siementiedosto vs. elävä tallennustila

Kun `MovieService`-luokka päivitettiin pysyvään tallennukseen, vastaan tuli kiinnostava ja opettavainen havainto: vaikka elokuvia muokattiin tai poistettiin ja muutokset pysyivät tallessa uudelleenkäynnistysten välillä, projektikansiossa oleva `movies.json` säilyi täysin muuttumattomana.

Syy on mobiilialustojen arkkitehtuurissa: sovelluksessa on käytännössä **kaksi eri `movies.json`-tiedostoa**:

* **Staattinen tiedosto (`Resources/Raw/movies.json`):** Asennuspaketin mukana kulkeva lukutilan *siementiedosto* (seed data), eli sovelluksen "tehdasasetukset". Sovellus lukee tämän vain kerran.
* **Elävä tiedosto (`FileSystem.AppDataDirectory/movies.json`):** Käyttöjärjestelmän sovellukselle varaama oma tallennustila. Ensimmäisellä käynnistyksellä siementiedosto kopioidaan tänne, ja sen jälkeen kaikki lisäykset, muokkaukset ja poistot kirjoitetaan yksinomaan tähän elävään kopioon.

Samalla vastuunjako pysyi puhtaana: `MovieService` hoitaa pelkän levy-I/O:n ja `MovieRepository` huolehtii muistissa olevasta `ObservableCollection`-listasta sekä kutsuu tallennusta jokaisen muutoksen jälkeen.

---

## 2. Koko CRUD-ketju ja XAML-rakenteen uudelleenkäyttö

Pääsivulle (`MainPage.xaml`) lisättiin alalaitaan kiinteä **Lisää elokuva** -painike. Samalla kerrattiin tärkeä `Grid`-asettelun nyrkkisääntö:
* Yläosaan vieritettävä sisältö ja alaosaan kiinteä painike saadaan määrittämällä **`RowDefinitions="*, Auto"`**.
* `Grid.Row`-attribuutti toimii vain silloin, kun elementti on suoraan `<Grid>`-tagin lapsena, ei `VerticalStackLayout`:n sisällä.

Uuden elokuvan lisäysnäkymä (`AddMoviePage`) saatiin rakennettua nopeasti kierrättämällä jo valmista `MovieDetailPage`-pohjaa – riitti, että poisto-painike otettiin pois ja sivu kytkettiin uuteen `AddMovieViewModel`-luokkaan.

`AddMovieViewModel`:in kohdalla tuli pari hyvää muistutusta:
* **Ei `[QueryProperty]`-attribuuttia**, koska lisäysnäkymään ei tuoda olemassa olevaa elokuvaa listalta, vaan alustetaan tyhjä `new HorrorMovie()`.
* **Hot Reloadin rajat:** C#-rakenteiden, DI-rekisteröintien tai MVVM-attribuuttien muokkaamisen jälkeen Hot Reload ei aina päivitä lähdekoodigeneraattoreita puhtaasti lennossa. Lopulta puhdas pysäytys ja uudelleenkäännös (`F5`) herätti koko `SaveCommand`-ketjun henkiin.

Testidatana toimi suomalainen kulttiklassikko *Kuutamosonaatti 2: Kadunlakaisijat* (Olli Soinio, 1991), jolla varmistettiin sekä lisäys, takaisin navigointi että ääkkösten säilyminen JSON-tallennuksessa.

---

## 3. AboutPage, StringFormat ja asettelun hiominen

Seuraavaksi toteutettiin sovelluksen tiedot näyttävä `AboutPage` omalla `AboutViewModel`:illaan, jossa versionumero luetaan suoraan sovelluksen metadatoista (`AppInfo.Current.VersionString`).

XAML:n puolella vastaan tuli pari näppärää yksityiskohtaa:
* **Merkkijonojen yhdistäminen:** XAML:ssa ei voi ketjuttaa tekstiä ja `{Binding}`-lauseketta `+`-operaattorilla. Siistein ratkaisu on käyttää **`StringFormat`**-ominaisuutta suoraan sidonnassa:
  ```xml
  <Label Text="{Binding VersionNumber, StringFormat='Versio: {0}'}"/>
