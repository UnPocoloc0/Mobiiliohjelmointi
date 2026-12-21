using System.Collections.ObjectModel;
using BookDemo.Models;

namespace BookDemo.Services;

public class BookRepository
{
    private readonly BookService bookService;

    public ObservableCollection<Book> Books { get; } = new();

    public bool IsLoaded { get; set; } 

    public BookRepository(BookService bookService)
    {
        this.bookService = bookService;
    }

    public async Task LoadAsync()
    {
        if (IsLoaded)
            return;

        List<Book> books = await bookService.LoadBooksAsync();

        Books.Clear();

        foreach (Book book in books)
            Books.Add(book);

        IsLoaded = true;
    }


    public async Task AddAsync(Book book)

    {
        Books.Add(book);
        await SaveAsync();

    }

    public async Task RemoveAsync(Book book)
    {
        Books.Remove(book);
        await SaveAsync();
    }

    public int GetNextId()
    {

        return Books.Count == 0 ? 1 : Books.Max(book => book.Id) + 1;

    }
    private async Task SaveAsync()
    {
        await bookService.SaveBooksAsync(Books);
    }
}

