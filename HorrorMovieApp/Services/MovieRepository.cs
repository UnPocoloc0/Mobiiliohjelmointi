using System.Collections.ObjectModel;
using HorrorMovieApp.Models;

namespace HorrorMovieApp.Services;

public class MovieRepository
{

    private readonly MovieService movieService;
    public ObservableCollection<HorrorMovie> Movies { get; } = new();



    public MovieRepository(MovieService movieService)
    {
        this.movieService = movieService;
    }





}
