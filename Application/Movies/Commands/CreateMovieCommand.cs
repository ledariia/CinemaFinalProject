using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Application.Movies.Exceptions;
using Domain.Genres;
using Domain.Movies;
using LanguageExt;
using MediatR;

namespace Application.Movies.Commands;

public record CreateMovieCommand : IRequest<Either<MovieException, Movie>>
{
    public required string Title { get; init; }
    public required string Description { get; init; }
    public MovieDetails? Details { get; init; }
    public required IReadOnlyList<Guid> GenreIds { get; init; }
}

public class CreateMovieCommandHandler(
    IMovieRepository movieRepository,
    IGenreRepository genreRepository,
    IEmailSendingService emailSendingService)
    : IRequestHandler<CreateMovieCommand, Either<MovieException, Movie>>
{
    public async Task<Either<MovieException, Movie>> Handle(
        CreateMovieCommand request,
        CancellationToken cancellationToken)
    {
        var existingMovie = await movieRepository.GetByTitle(request.Title, cancellationToken);

        return await existingMovie.Match<Task<Either<MovieException, Movie>>>(
            m => Task.FromResult<Either<MovieException, Movie>>(new MovieAlreadyExistsException(m.Id)),
            () => CheckGenresAndCreate(request, cancellationToken));
    }

    private async Task<Either<MovieException, Movie>> CheckGenresAndCreate(
        CreateMovieCommand request,
        CancellationToken cancellationToken)
    {
        var genreIds = request.GenreIds.Distinct().Select(x => new GenreId(x)).ToList();
        var existingGenres = await genreRepository.GetByIds(genreIds, cancellationToken);
        var existingGenreIds = existingGenres.Select(x => x.Id).ToHashSet();
        var missingGenreIds = genreIds.Where(id => !existingGenreIds.Contains(id)).ToList();

        if (missingGenreIds.Count > 0)
        {
            return new MovieGenresNotFoundException(MovieId.Empty(), missingGenreIds);
        }

        return await CreateEntity(request, genreIds, cancellationToken);
    }

    private async Task<Either<MovieException, Movie>> CreateEntity(
        CreateMovieCommand request,
        IReadOnlyList<GenreId> genreIds,
        CancellationToken cancellationToken)
    {
        try
        {
            var entity = Movie.New(MovieId.New(), request.Title, request.Description, request.Details);
            await movieRepository.Add(entity, cancellationToken);

            var movieGenres = genreIds.Select(g => MovieGenre.New(entity.Id, g)).ToList();
            await movieRepository.AddGenres(movieGenres, cancellationToken);

            await emailSendingService.SendEmailAsync(
                "admin@cinema.local",
                "New movie created",
                $"Movie '{entity.Title}' has been created.",
                cancellationToken);

            var created = await movieRepository.GetById(entity.Id, cancellationToken);
            return created.IfNone(entity);
        }
        catch (Exception exception)
        {
            return new UnhandledMovieException(MovieId.Empty(), exception);
        }
    }
}