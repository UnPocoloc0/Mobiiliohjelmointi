using System.Text.Json;
using HorrorMovieApp.Models;

namespace HorrorMovieApp.Services;

public class MovieService
{
    /*

    Avaa movies.json-tiedoston sovelluksen paketista (FileSystem.OpenAppPackageFileAsync).

    Lukee tekstin tiedostosta (StreamReader).

    Kääntää JSON-tekstin List<HorrorMovie>-listaksi (JsonSerializer.Deserialize).

    Palauttaa listan (tai tyhjän listan [], jos tiedosto oli tyhjä).
    */


    private const string FileName = "movies.json";

    private readonly JsonSerializerOptions jsonSerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    private string DataFilePath =>
        Path.Combine(FileSystem.AppDataDirectory, FileName);
    
    // TODO: Muokkaa tämä metodi psyvyään tallennukseen
    public async Task<List<HorrorMovie>> GetMoviesAsync()
    {
        using Stream stream = await FileSystem.Current.OpenAppPackageFileAsync(FileName);

        using StreamReader reader = new(stream);
        string json = await reader.ReadToEndAsync();

        return JsonSerializer.Deserialize<List<HorrorMovie>>(
            json,
            jsonSerializerOptions) ?? new List<HorrorMovie>();
    }

    public async Task SaveMoviesAsync(IEnumerable<HorrorMovie> movies)
    {
        string json = JsonSerializer.Serialize(movies, jsonSerializerOptions);
        await File.WriteAllTextAsync(DataFilePath, json);
    }

    //TODO: Tee alkudatan lukeminen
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


