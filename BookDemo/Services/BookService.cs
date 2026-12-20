using System.Text.Json;
using BookDemo.Models;


namespace BookDemo.Services;

public class BookService
{
    public async Task<List<Book>> LoadBooksAsync()
    {
        using Stream stream = await FileSystem.Current.OpenAppPackageFileAsync("books.json");

        using StreamReader reader = new(stream);
        string json = await reader.ReadToEndAsync();

        return JsonSerializer.Deserialize<List<Book>>(
            json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new List<Book>(); 
    }
}
