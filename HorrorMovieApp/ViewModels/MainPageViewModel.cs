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

    [ObservableProperty]
    private string searchTxt = string.Empty;

    [ObservableProperty]
    private ObservableCollection<HorrorMovie> filteredMovies;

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


        await Shell.Current.GoToAsync(nameof(MovieDetailPage), new Dictionary<string, object>
        {
            { "Movie", movie }
        });
    }

    public void ApplyFilter()
    {
        filteredMovies.Clear();

        if (String.IsNullOrWhiteSpace(searchTxt))
        {
            foreach (HorrorMovie movie in repository.Movies)
            {
                filteredMovies.Add(movie);
            }
        }

        foreach (HorrorMovie movie in repository.Movies)
        {
            bool titleMatches = false;
            bool directorMatches = false;
            bool castMatches = false;
         

            if (movie.Title != null)
            {
                titleMatches = movie.Title.Contains(searchTxt, StringComparison.OrdinalIgnoreCase);
            }
            if (movie.Director != null)
            {
                directorMatches = movie.Director.Contains(searchTxt, StringComparison.OrdinalIgnoreCase);
            }
            if (movie.Cast != null)
            {
                castMatches = movie.Cast.Contains(searchTxt, StringComparison.OrdinalIgnoreCase);
            }

            if (titleMatches || directorMatches || castMatches)
            {
                filteredMovies.Add(movie);
            }

        }


    }


}


 

   
