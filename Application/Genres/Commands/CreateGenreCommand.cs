using Application.Common.Interfaces.Repositories;
using Application.Genres.Exceptions;
using Domain.Genres;
using LanguageExt;
using MediatR;

namespace Application.Genres.Commands;

public record CreateGenreCommand : IRequest<Either<GenreException, Genre>>
{
    public required string Name { get; init; }
}

public class CreateGenreCommandHandler(IGenreRepository genreRepository)
    : IRequestHandler<CreateGenreCommand, Either<GenreException, Genre>>
{
    public async Task<Either<GenreException, Genre>> Handle(
        CreateGenreCommand request,
        CancellationToken cancellationToken)
    {
        var existingGenre = await genreRepository.GetByName(request.Name, cancellationToken);

        return await existingGenre.Match<Task<Either<GenreException, Genre>>>(
            g => Task.FromResult<Either<GenreException, Genre>>(new GenreAlreadyExistsException(g.Id)),
            () => CreateEntity(request, cancellationToken));
    }

    private async Task<Either<GenreException, Genre>> CreateEntity(
        CreateGenreCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var entity = Genre.New(GenreId.New(), request.Name);
            return await genreRepository.Add(entity, cancellationToken);
        }
        catch (Exception exception)
        {
            return new UnhandledGenreException(GenreId.Empty(), exception);
        }
    }
}