namespace Domain.Movies;

public class Movie
{
    public MovieId Id { get; }
    public string Title { get; private set; }
    public string Description { get; private set; }
    public DateTime CreatedAt { get; }
    public DateTime? UpdatedAt { get; private set; }
    public MovieDetails Details { get; private set; } = MovieDetails.Empty();
    public ICollection<MovieGenre> Genres { get; } = [];
    public ICollection<MovieImage> Images { get; } = [];

    private Movie(MovieId id, string title, string description, DateTime createdAt, DateTime? updatedAt)
        => (Id, Title, Description, CreatedAt, UpdatedAt) = (id, title, description, createdAt, updatedAt);

    public static Movie New(MovieId id, string title, string description, MovieDetails? details = null)
        => new(id, title, description, DateTime.UtcNow, null)
        {
            Details = details ?? MovieDetails.Empty()
        };

    public void UpdateDetails(string title, string description, MovieDetails? details)
    {
        Title = title;
        Description = description;
        Details = details ?? MovieDetails.Empty();
        UpdatedAt = DateTime.UtcNow;
    }
}