using System.Text.Json;
using HorrorMovieApp.Models;

namespace HorrorMovieApp.Services;

public class MovieService
{

    private const string FileName = "movies.json";

    private readonly JsonSerializerOptions jsonSerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    // Tässä kopiossa asuu elävä data elokuvista
    private string DataFilePath =>
        Path.Combine(FileSystem.AppDataDirectory, FileName);
    
    // TODO: Muokkaa tämä metodi psyvyään tallennukseen
    public async Task<List<HorrorMovie>> GetMoviesAsync()
    {
        if (!File.Exists(DataFilePath))
        {
            List<HorrorMovie> initialMovies = await LoadInitialMoviesAsync();
                await SaveMoviesAsync(initialMovies);
        }

        string json = await File.ReadAllTextAsync(DataFilePath);

        return JsonSerializer.Deserialize<List<HorrorMovie>>(
            json,
            jsonSerializerOptions) ?? new List<HorrorMovie>();
    
    }


    public async Task SaveMoviesAsync(IEnumerable<HorrorMovie> movies)
    {
        string json = JsonSerializer.Serialize(movies, jsonSerializerOptions);
        await File.WriteAllTextAsync(DataFilePath, json);
    }

    //Tee alkudatan lukeminen, jos tiedostopolkua ei löydy
    private async Task<List<HorrorMovie>> LoadInitialMoviesAsync()
    {
        using Stream stream = await FileSystem.Current.OpenAppPackageFileAsync(FileName);

        using StreamReader reader = new(stream);
        string json = await reader.ReadToEndAsync();

        return JsonSerializer.Deserialize<List<HorrorMovie>>(
            json,
            jsonSerializerOptions) ?? new List<HorrorMovie>();

    }
}


