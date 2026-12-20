using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BookDemo.Models;
using BookDemo.Views;
using BookDemo.Services;

namespace BookDemo.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly BookService bookService = new();

    [ObservableProperty]
    private string pageTitle = "Kirjalista";

    [ObservableProperty]
    private string statusMessage = "Kirjoja ei ole vielä ladattu";

    [ObservableProperty]
    private bool isLoading;

    public ObservableCollection<Book> Books { get; } = new();

    [RelayCommand]
    private async Task LoadBooksAsync()
    {
        if (IsLoading)
            return;

        try
        {
            IsLoading = true;
            StatusMessage = "Ladataan kirjoja...";

            List<Book> books = await bookService.LoadBooksAsync();

            Books.Clear();

            foreach (Book book in books)
                Books.Add(book);
            StatusMessage = $"Ladattu {Books.Count} kirjaa";

        }
        catch (Exception ex)
        {

            StatusMessage = $"Kirjojen lataaminen epäonnistui: {ex.Message}";
        }
        finally
        {
            isLoading = false;
        }

    }

    //public MainViewModel()
    //{
    //    Books.Add(new Book
    //    {
    //        Id = 1,
    //        Title = "Testikirja",
    //        Author = "Testikirjailija",
    //        Description = "Ensimmäinen ViewModelista näytettävä kirja"
    //    });
    //}

    //[RelayCommand]
    //private void AddTestBook()
    //{
    //    int nextId = Books.Count + 1;

    //    Books.Add(new Book
    //    {
    //        Id = nextId,
    //        Title = $"Testikirja {nextId}",
    //        Author = "Testikirjailija",
    //        Description = "RelayCommand-komennolla lisätty kirja"
    //    });
    //}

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

}


