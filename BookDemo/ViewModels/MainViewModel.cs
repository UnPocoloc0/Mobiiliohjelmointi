using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BookDemo.Models;
using BookDemo.Services;
using BookDemo.Views;

namespace BookDemo.ViewModels;

public partial class MainViewModel : ObservableObject
{
    //private readonly BookService bookService = new();

    private readonly BookRepository repository;

    public ObservableCollection<Book> Books => repository.Books;


    [ObservableProperty]
    private string pageTitle = "Kirjalista";

    [ObservableProperty]
    private string statusMessage = "Kirjoja ei ole vielä ladattu";

    [ObservableProperty]
    private bool isLoading;

    //public ObservableCollection<Book> Books { get; } = new();

    public MainViewModel(BookRepository repository)
    {
        this.repository = repository;
    }

    [RelayCommand]
    private async Task LoadBooksAsync()
    {
        if (IsLoading)
            return;

        try
        {
            IsLoading = true;
            StatusMessage = "Ladataan kirjoja...";

            await repository.LoadAsync();
            StatusMessage = $"Kirjoja yhteensä: {Books.Count}";

            //List<Book> books = await bookService.LoadBooksAsync();

            //Books.Clear();

            //foreach (Book book in books)
            //    Books.Add(book);
            //StatusMessage = $"Ladattu {Books.Count} kirjaa";

        }
        catch (Exception ex)
        {

            StatusMessage = $"Kirjojen lataaminen epäonnistui: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
  
        }

    }


    [RelayCommand]
    private async Task GoToAddBookAsync()
    {
        await Shell.Current.GoToAsync(nameof(AddBookPage));
    }

    [RelayCommand]
    private async Task GoToAboutAsync()
    {
        await Shell.Current.GoToAsync(nameof(AboutPage));
    }

    [RelayCommand]
    private async Task DeleteBookAsync(Book book)
    {
        if (book is null)
            return;

        bool delete = await Shell.Current.DisplayAlert(
            "Poista kirja",
            $"Poistetaanko {book.Title}?",
            "Poista",
            "Peruuta");

        repository.Remove(book);
        StatusMessage = $"Kirja poistettu. Kirjoja yhteensä: {Books.Count}";
    }

}


