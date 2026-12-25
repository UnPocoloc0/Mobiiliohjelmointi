using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace HorrorMovieApp.ViewModels;

public partial class AboutViewModel : ObservableObject 
{


    public string AppName { get; } = "HorrorMovieApp";
    public double VersionNumber { get; } = 1.2;

    public string Developer { get; } = "Simo Loikkanen";

    public string Description { get; } = "Mainstream kauhuelokuvien tietoja hallinnoiva sovellus";

    [RelayCommand]
    private async Task CancelAsync()
    {
        await Shell.Current.GoToAsync("..");
    }

}
