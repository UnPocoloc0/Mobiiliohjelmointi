using System.Collections.ObjectModel;
using HorrorMovieApp.Models;

namespace HorrorMovieApp.Services;

public class MovieRepository
{

    private readonly MovieService movieService;
    public ObservableCollection<HorrorMovie> Movies { get; } = new();

    public bool IsLoaded { get; set; }



    public MovieRepository(MovieService movieService)
    {
        this.movieService = movieService;
    }


    public async Task LoadAsync()
    {
        if (IsLoaded)
        {
            return;
        }

        List<HorrorMovie> movies = await movieService.GetMoviesAsync();

            Movies.Clear();

            foreach (HorrorMovie movie in movies)
            {
                Movies.Add(movie);
            }
            IsLoaded = true;
       
    }

    public async Task AddAsync(HorrorMovie movie)
    {
        Movies.Add(movie);
        await SaveAsync();
    }

    public async Task RemoveAsync(HorrorMovie movie)
    {
        Movies.Remove(movie);
        await SaveAsync();
    }

    public async Task UpdateAsync(HorrorMovie updatedMovie)
    {
        for (int i = 0; i < Movies.Count; i++)
        {
            HorrorMovie currentMovie = Movies[i];

            if (currentMovie.Id == updatedMovie.Id)
            {
                Movies[i] = updatedMovie;
                await SaveAsync();
                return;
            }


        }
    }

    private async Task SaveAsync()
    {
        await movieService.SaveMoviesAsync(Movies);
    }
}
