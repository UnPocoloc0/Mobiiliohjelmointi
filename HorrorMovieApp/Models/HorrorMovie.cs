namespace HorrorMovieApp.Models;

public class HorrorMovie
{


    int Id { get; set; }
    string Title { get; set; } = string.Empty;
    string Director { get; set; } = string.Empty;
    string SubGenre { get; set; } = string.Empty;
    string Cast {  get; set; } = string.Empty;
    string Description { get; set; } = string.Empty;
    int ReleaseYear { get; set; }
    int DurationMinutes { get; set; }
    int ScareRateing { get; set; }
}

