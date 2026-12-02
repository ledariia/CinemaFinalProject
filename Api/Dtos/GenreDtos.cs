using Domain.Genres;

namespace WebApplication1.Dtos;

public record GenreDto(
    Guid Id,
    string Name,
    DateTime CreatedAt)
{
    public static GenreDto FromDomainModel(Genre genre)
        => new(genre.Id.Value, genre.Name, genre.CreatedAt);
}

public record CreateGenreDto(string Name);