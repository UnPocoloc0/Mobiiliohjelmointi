using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BookDemo.Models;
using BookDemo.Services;
using BookDemo.Views;

namespace BookDemo.ViewModels;

public partial class MainViewModel : ObservableObject
{
    public int BookCount => Books.Count;

    private readonly BookRepository repository;

    public ObservableCollection<Book> Books => repository.Books;


    [ObservableProperty]
    private string pageTitle = "Kirjalista";

    [ObservableProperty]
    private string statusMessage = "Kirjoja ei ole vielä ladattu";

    [ObservableProperty]
    private bool isLoading;


    public MainViewModel(BookRepository repository)
    {
        this.repository = repository;

        Books.CollectionChanged += (_, _) =>
        {
            OnPropertyChanged(nameof(BookCount));

            StatusMessage = $"Kirjalista päivitetty, Kirjoja yhteensä: {Books.Count}";
        };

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

        bool delete = await Shell.Current.DisplayAlertAsync(
            "poista kirja",
            $"poistetaanko {book.Title}?",
            "poista",
            "peruuta");

        if (!delete)
            return;

        try
        {
            await repository.RemoveAsync(book);

            StatusMessage = $"Kirja poistettu. Kirjoja yhteensä: {Books.Count}";
        }
        catch (Exception ex)
        {

            StatusMessage = $"Poistaminen epäonnistui: {ex.Message}";
        }
    }


}


