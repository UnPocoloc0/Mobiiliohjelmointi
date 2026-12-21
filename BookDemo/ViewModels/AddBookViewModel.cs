using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BookDemo.Models;
using BookDemo.Services;

namespace BookDemo.ViewModels;


public partial class AddBookViewModel : ObservableObject
{
    private readonly BookRepository repository;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string title = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string author = string.Empty;


    //[ObservableProperty]
    //private string title = string.Empty;

    //[ObservableProperty]
    //private string author = string.Empty;

    [ObservableProperty]
    private string description = string.Empty;

    [ObservableProperty]
    private string validationMessage = string.Empty;


    public AddBookViewModel(BookRepository repository)
    {
        this.repository = repository;
    }

    private bool CanSave()
    {
        return !string.IsNullOrWhiteSpace(Title) 
            && !string.IsNullOrWhiteSpace(Author);
    }

    [RelayCommand(CanExecute = nameof(CanSave))]
    private async Task SaveAsync()
    {

        Book newBook = new()
        {
            Id = repository.GetNextId(),
            Title = Title.Trim(),
            Author = Author.Trim(),
            Description = Description.Trim()
        };

        repository.Add(newBook);

        await Shell.Current.GoToAsync("..");
    }



    [RelayCommand]
    private async Task CancelAsync()
    {
        await Shell.Current.GoToAsync("..");
    }

}


