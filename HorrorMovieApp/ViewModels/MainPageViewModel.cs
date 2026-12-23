using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HorrorMovieApp.Services;
using System.Collections.ObjectModel;
using HorrorMovieApp.Views;
using HorrorMovieApp.Models;

namespace HorrorMovieApp.ViewModels;

public partial class MainPageViewModel : ObservableObject
{
    // TODO: Toteuta elokuvan lisäys ja tallennus myöhemmin

    private readonly MovieRepository repository;

    public ObservableCollection<HorrorMovie> Movies => repository.Movies;

    [ObservableProperty]
    private string msg;

    public MainPageViewModel(MovieRepository repository)
    {

        this.repository = repository;
    }


    [RelayCommand]
    private async Task GoToAboutPageAsync()
    {
        await Shell.Current.GoToAsync(nameof(AboutPage));
    }

    [RelayCommand]
    private async Task GoToAddMoviePageAsync()
    {
        await Shell.Current.GoToAsync(nameof(AddMoviePage));
    }
   

    [RelayCommand]
    private async Task GoToMovieDetailPageAsync()
    {
        await Shell.Current.GoToAsync(nameof(MovieDetailPage));
    }

    [RelayCommand]
    public async Task LoadMoviesAsync()
    {
        try
        {
            await repository.LoadAsync();
            msg = $"Elokuvien määrä: {Movies.Count}";

        }
        catch (Exception ex)
        {

            msg = $"{ex.Message}";
        }
    }
    [RelayCommand]
    private async Task GoToMovieDetailAsync(HorrorMovie movie)
    {
        if (movie is null)
            return;

        //await Shell.Current.DisplayAlert("Valittu elokuva", $"{movie.Title} ({movie.ReleaseYear})", "OK");

        //Navigoi MovieDetailPage-sivulle ja välittää valitun elokuvan("Movie" - avaimella).
        // Shell etsii AppShell.xaml.cs:ään rekisteröidyn reitin, luo sivun(ja sen ViewModelin DI:n kautta)
        // ja asettaa dictionaryn arvon[QueryProperty]-attribuutin avulla suoraan MovieDetailPageViewModel.Movie - ominaisuuteen.

        /*
         Reitin haku (nameof(MovieDetailPage)): AppShell.xaml.cs:ssä oleva Routing.RegisterRoute(nameof(MovieDetailPage), typeof(MovieDetailPage)) toimii ikään kuin puhelinluettelona — Shell tietää, mikä sivu luodaan, kun sille annetaan kyseinen nimi.

        Datan paketointi (Dictionary): { "Movie", movie } pakkaa napautetun HorrorMovie-olion "kirjekuoreen", jonka päällä lukee tarra "Movie".

        Vastaanotto ([QueryProperty]): Kun MovieDetailPage avautuu, sen ViewModelissa oleva [QueryProperty(nameof(Movie), "Movie")] avaa kuoren, tunnistaa tarran "Movie" ja syöttää olion suoraan kohdesivun Movie-ominaisuuteen.


        GoToAsync on .NET MAUI:n valmis sisäänrakennettu metodi, joka kuuluu Shell-luokkaan (Microsoft.Maui.Controls.Shell).

        Et ole itse määritellyt sitä missään — käytät sitä staattisen Shell.Current -ominaisuuden kautta, joka osoittaa parhaillaan käynnissä olevaan AppShell-olioon.
        Se, mikä on sinun itse määrittelemääsi tuossa kutsussa:

        nameof(MovieDetailPage) — sinun oman sivuluokkasi nimi (jonka rekisteröit reitiksi AppShell.xaml.cs:ssä Routing.RegisterRoute-metodilla).

        { "Movie", movie } — sinun keksimäsi avainnimi "Movie" ja välitettävä HorrorMovie-olio.

        Itse GoToAsync-metodi hoitaa kaiken raskaan työn taustalla: etsii reitin, pyytää DI-kontilta uuden sivun ja ViewModelin, välittää parametrit ja animoi siirtymän ruudulle.
         */
        await Shell.Current.GoToAsync(nameof(MovieDetailPage), new Dictionary<string, object>
        {
            { "Movie", movie }
        });
    }
}


 

   
