using System.Text.Json;
using BookDemo.Models;

namespace BookDemo.Services;

public class BookService
{
    private const string FileName = "books.json";

    private readonly JsonSerializerOptions jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
 
    };

    private string DataFilePath =>
        Path.Combine(FileSystem.AppDataDirectory, FileName);


    public async Task<List<Book>> LoadBooksAsync()
    {

        if (!File.Exists(DataFilePath))
        {
            List<Book> initialBooks = await LoadInitialBooksAsync();
            await SaveBooksAsync(initialBooks);
            return initialBooks;
        }
        string json = await File.ReadAllTextAsync(DataFilePath);

        return JsonSerializer.Deserialize<List<Book>>(
            json,
            jsonOptions) ?? new List<Book>();
        }

        public async Task SaveBooksAsync(IEnumerable<Book> books)
        {
            string json = JsonSerializer.Serialize(books, jsonOptions);
            await File.WriteAllTextAsync(DataFilePath, json);
        }

        private async Task<List<Book>> LoadInitialBooksAsync()
        {

            using Stream stream = await FileSystem.Current.OpenAppPackageFileAsync(FileName);


            using StreamReader reader = new(stream);
            string json = await reader.ReadToEndAsync();

            return JsonSerializer.Deserialize<List<Book>>(
            json,
            jsonOptions) ?? new List<Book>();
    }
}
