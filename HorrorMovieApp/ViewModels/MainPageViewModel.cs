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
        await Shell.Current.GoToAsync(nameof(MovieDetailPage), new Dictionary<string, object>
        {
            { "Movie", movie }
        });
    }
}


 

   
