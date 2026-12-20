using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BookDemo.Models;

namespace BookDemo.ViewModels;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private string pageTitle = "Kirjalista";

    public ObservableCollection<Book> Books { get; } = new();

    public MainViewModel()
    {
        Books.Add(new Book
        {
            Id = 1,
            Title = "Testikirja",
            Author = "Testikirjailija",
            Description = "Ensimmäinen ViewModelista näytettävä kirja"
        });
    }

    [RelayCommand]
    private void AddTestBook()
    {
        int nextId = Books.Count + 1;

        Books.Add(new Book
        {
            Id = nextId,
            Title = $"Testikirja {nextId}",
            Author = "Testikirjailija",
            Description = "RelayCommand-komennolla lisätty kirja"
        });
    }


}


