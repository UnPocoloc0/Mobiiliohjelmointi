using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HorrorMovieApp.Services;
using HorrorMovieApp.Models;

namespace HorrorMovieApp.ViewModels;

public partial class MovieDetailViewModel : ObservableObject
{
    private readonly MovieRepository repository;

    public MovieDetailViewModel(MovieRepository repository)
    {
        this.repository = repository;

    }

    [RelayCommand]
    private async Task SaveAsync()
    {

    }

    [RelayCommand]
    private async Task DeleteAsync()
    {

    }
    

    [RelayCommand]
    private async Task CancelAsync()
    {
        await Shell.Current.GoToAsync("..");
    }
    // TODO: Toteuta elokuvan lisäys ja tallennus myöhemmin

    



}