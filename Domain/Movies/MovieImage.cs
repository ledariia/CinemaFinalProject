namespace Domain.Movies;

public class MovieImage
{
    public MovieImageId Id { get; }
    public string OriginalName { get; }
    public MovieId MovieId { get; }
    public Movie? Movie { get; }

    private MovieImage(MovieImageId id, string originalName, MovieId movieId)
        => (Id, OriginalName, MovieId) = (id, originalName, movieId);

    public static MovieImage New(MovieImageId id, string originalName, MovieId movieId)
        => new(id, originalName, movieId);
}