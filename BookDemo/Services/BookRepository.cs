using System.Collections.ObjectModel;
using System.Security.Cryptography.X509Certificates;
using BookDemo.Models;

namespace BookDemo.Services;

internal class BookRepository
{
    private readonly BookService bookservice;

    public ObservableCollection<Book> Books { get; } = new();

    public bool IsLoaded { get; set; } 

    public BookRepository(BookService bookService)
    {
        this.bookservice = bookService;
    }

    public async Task LoadAsync()
    {
        if (IsLoaded)
            return;

        List<Book> books = await bookservice.LoadBooksAsync();

        Books.Clear();

        foreach (Book book in books)
            Books.Add(book);

        IsLoaded = true;
    }


    public void Add(Book book)

    {
        Books.Add(book);
    }

    public void Remove(Book book)
    {
        Books.Remove(book);
    }

    public int GetNextId()
    {

    return Books.Count == 0 ? 1 : Books.Max(book => book.Id) + 1;

    }
}

