using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HorrorMovieApp.Views;

namespace HorrorMovieApp.ViewModels;

public partial class MainPageViewModel : ObservableObject
{
    // TODO: Toteuta elokuvan lisäys ja tallennus myöhemmin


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

}


 

   
