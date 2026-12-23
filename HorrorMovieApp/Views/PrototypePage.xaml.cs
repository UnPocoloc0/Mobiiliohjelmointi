//using HorrorMovieApp.ViewModels;

//namespace HorrorMovieApp.Views;

//public partial class PrototypePage : ContentPage
//{
//    private readonly MainPageViewModel viewModel;

//    public PrototypePage(MainPageViewModel viewModel)
//    {
//        InitializeComponent();
//        this.viewModel = viewModel;
//        BindingContext = viewModel;
//    }

//    protected override async void OnAppearing()
//    {
//        base.OnAppearing();
//        await viewModel.LoadMoviesAsync();
//    }
//}

using HorrorMovieApp.ViewModels;

namespace HorrorMovieApp.Views;

public partial class PrototypePage : ContentPage
{
    private readonly MainPageViewModel viewModel;
    public PrototypePage(MainPageViewModel viewModel)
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
}

