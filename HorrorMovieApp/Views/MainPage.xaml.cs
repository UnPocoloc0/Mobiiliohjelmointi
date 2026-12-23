using HorrorMovieApp.ViewModels;

namespace HorrorMovieApp.Views;

public partial class MainPage : ContentPage
{
    private readonly MainPageViewModel viewModel;

    public MainPage(MainPageViewModel viewModel)
    {
        InitializeComponent();
        this.viewModel = viewModel;
        BindingContext = viewModel;
    }




    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await viewModel.LoadMoviesAsync();
    }
    //protected override void OnAppearing()
    //{
    //    base.OnAppearing();


    //    viewModel.LoadMoviesCommand.Execute(null);
    //}
}
