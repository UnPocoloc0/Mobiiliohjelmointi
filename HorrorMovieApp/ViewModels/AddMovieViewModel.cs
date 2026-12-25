using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HorrorMovieApp.Services;
using HorrorMovieApp.Models;


namespace HorrorMovieApp.ViewModels;


public partial class AddMovieViewModel : ObservableObject
{

    private readonly MovieRepository repository;
    // TODO: Toteuta elokuvan lisäys ja tallennus myöhemmin
    [ObservableProperty]
    private HorrorMovie movie = new();

    public AddMovieViewModel(MovieRepository repository)
    {
        this.repository = repository;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (Movie is null)
        {
            return;
        }

        await repository.AddAsync(Movie);
        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    private async Task CancelAsync()
    {
        await Shell.Current.GoToAsync("..");
    }

}