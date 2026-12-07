using Domain.Movies;

namespace WebApplication1.Dtos;

public record MovieImageDto(
    Guid Id,
    string OriginalName,
    Guid MovieId)
{
    public static MovieImageDto FromDomainModel(MovieImage image)
        => new(image.Id.Value, image.OriginalName, image.MovieId.Value);
}