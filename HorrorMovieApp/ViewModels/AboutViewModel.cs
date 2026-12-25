using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace HorrorMovieApp.ViewModels;

public partial class AboutViewModel : ObservableObject 
{
    string app = "HorrorMovieApp";
    double versionNumber = 1.0;

    string developer = "Simo Loikkanen";

    string description = "Mainstream horrow movie collection";

    [RelayCommand]
    private async Task CancelAsync()
    {
        await Shell.Current.GoToAsync("..");
    }

}
