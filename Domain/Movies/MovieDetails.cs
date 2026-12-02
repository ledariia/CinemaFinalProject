namespace Domain.Movies;

public record MovieDetails(
    string? Director,
    string? Country,
    int? DurationMinutes)
{
    public static MovieDetails Empty() => new(null, null, null);
}