namespace HorrorMovieApp.Models;

public class HorrorMovie
{


    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Director { get; set; } = string.Empty;
    public string SubGenre { get; set; } = string.Empty;
    public string Cast {  get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int ReleaseYear { get; set; }
    public int DurationMinutes { get; set; }
    public int ScareRating { get; set; }
}

