// `using ...ViewModels` tuo MainViewModel-luokan tämän tiedoston käyttöön.
using BookDemo.ViewModels;

namespace BookDemo;

public partial class MainPage : ContentPage
{
	private readonly MainViewModel viewModel;

	public MainPage(MainViewModel viewModel)
	{

		InitializeComponent();
		

		this.viewModel = viewModel; 
		BindingContext = viewModel;

	}
    protected override void OnAppearing()
    {
        base.OnAppearing();

		//if (viewModel.Books.Count == 0)
		viewModel.LoadBooksCommand.Execute(null);
    }

}
