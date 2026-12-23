using Microsoft.Maui.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HorrorMovieApp.Models;
using HorrorMovieApp.Services;

namespace HorrorMovieApp.ViewModels;

[QueryProperty(nameof(Movie), "Movie")]
public partial class MovieDetailViewModel : ObservableObject
{
    private readonly MovieRepository repository;

    [ObservableProperty]
    private HorrorMovie movie = new();

    public MovieDetailViewModel(MovieRepository repository)
    {
        this.repository = repository;

    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (Movie is null) 
            return;
        await repository.UpdateAsync(Movie);
        await Shell.Current.GoToAsync("..");


    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (Movie is null)
            return;

        bool confirm = await Shell.Current.DisplayAlertAsync(
            "Poista elokuva",
            $"Halutako varmasti poistaa elokuvan \"{Movie.Title}\"?", 
            "Poista",
            "Peruuta");

        if (!confirm) return;
            
        await repository.RemoveAsync(Movie);
        await Shell.Current.GoToAsync("..");

    }
    

    [RelayCommand]
    private async Task CancelAsync()
    {
        await Shell.Current.GoToAsync("..");
    }
    // TODO: Toteuta elokuvan lisäys ja tallennus myöhemmin

    



}