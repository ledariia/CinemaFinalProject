using Domain.Movies;
using WebApplication1.Dtos;

namespace WebApplication1.Dtos;

public record MovieDetailsDto(
    string? Director,
    string? Country,
    int? DurationMinutes)
{
    public static MovieDetailsDto FromDomainModel(MovieDetails details)
        => new(details.Director, details.Country, details.DurationMinutes);

    public MovieDetails ToDomainModel()
        => new(Director, Country, DurationMinutes);
}

public record MovieDto(
    Guid Id,
    string Title,
    string Description,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    MovieDetailsDto Details,
    IReadOnlyList<GenreDto> Genres,
    IReadOnlyList<MovieImageDto> Images)
{
    public static MovieDto FromDomainModel(Movie movie)
        => new(
            movie.Id.Value,
            movie.Title,
            movie.Description,
            movie.CreatedAt,
            movie.UpdatedAt,
            MovieDetailsDto.FromDomainModel(movie.Details),
            movie.Genres
                .Where(x => x.Genre is not null)
                .Select(x => GenreDto.FromDomainModel(x.Genre!))
                .ToList(),
            movie.Images
                .Select(MovieImageDto.FromDomainModel)
                .ToList());
}

public record CreateMovieDto(
    string Title,
    string Description,
    MovieDetailsDto? Details,
    IReadOnlyList<Guid> GenreIds);

public record UpdateMovieDto(
    Guid Id,
    string Title,
    string Description,
    MovieDetailsDto? Details,
    IReadOnlyList<Guid> GenreIds);