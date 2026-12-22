using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace HorrorMovieApp.ViewModels;

public partial class MovieDetailViewModel : ObservableObject
{

    // TODO: Toteuta elokuvan lisäys ja tallennus myöhemmin

    [RelayCommand]
    private async Task CancesAsync()
    {
        await Shell.Current.GoToAsync("..");
    }
}