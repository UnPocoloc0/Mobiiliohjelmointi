using CommunityToolkit.Mvvm.ComponentModel;
namespace BookDemo.ViewModels;


public partial class AddBookViewModel : ObservableObject
{
    [ObservableProperty]
    private string title = string.Empty;

    [ObservableProperty]
    private string author = string.Empty;

    [ObservableProperty]
    private string description = string.Empty;

}


