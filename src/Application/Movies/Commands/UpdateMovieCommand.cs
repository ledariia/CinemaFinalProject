using Application.Common.Interfaces.Repositories;
using Application.Movies.Exceptions;
using Domain.Genres;
using Domain.Movies;
using LanguageExt;
using MediatR;

namespace Application.Movies.Commands;

public record UpdateMovieCommand : IRequest<Either<MovieException, Movie>>
{
    public required Guid MovieId { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public MovieDetails? Details { get; init; }
    public required IReadOnlyList<Guid> GenreIds { get; init; }
}

public class UpdateMovieCommandHandler(
    IMovieRepository movieRepository,
    IGenreRepository genreRepository)
    : IRequestHandler<UpdateMovieCommand, Either<MovieException, Movie>>
{
    public async Task<Either<MovieException, Movie>> Handle(
        UpdateMovieCommand request,
        CancellationToken cancellationToken)
    {
        var movieId = new MovieId(request.MovieId);
        using var transaction = await movieRepository.BeginTransaction(cancellationToken);

        try
        {
            var existingMovie = await movieRepository.GetById(movieId, cancellationToken);

            var result = await existingMovie.Match<Task<Either<MovieException, Movie>>>(
                m => ValidateAndUpdate(m, request, cancellationToken),
                () => Task.FromResult<Either<MovieException, Movie>>(new MovieNotFoundException(movieId)));

            if (result.IsRight)
            {
                transaction.Commit();
            }
            else
            {
                transaction.Rollback();
            }

            return result;
        }
        catch (Exception exception)
        {
            transaction.Rollback();
            return new UnhandledMovieException(movieId, exception);
        }
    }

    private async Task<Either<MovieException, Movie>> ValidateAndUpdate(
        Movie movie,
        UpdateMovieCommand request,
        CancellationToken cancellationToken)
    {
        var existingByTitle = await movieRepository.GetByTitle(request.Title, cancellationToken);
        var isDuplicateTitle = existingByTitle.Match(m => m.Id != movie.Id, () => false);

        if (isDuplicateTitle)
        {
            return new MovieAlreadyExistsException(movie.Id);
        }

        var genreIds = request.GenreIds.Distinct().Select(x => new GenreId(x)).ToList();
        var existingGenres = await genreRepository.GetByIds(genreIds, cancellationToken);
        var existingGenreIds = existingGenres.Select(x => x.Id).ToHashSet();
        var missingGenreIds = genreIds.Where(id => !existingGenreIds.Contains(id)).ToList();

        if (missingGenreIds.Count > 0)
        {
            return new MovieGenresNotFoundException(movie.Id, missingGenreIds);
        }

        movie.UpdateDetails(request.Title, request.Description, request.Details);
        await movieRepository.Update(movie, cancellationToken);

        var currentGenreIds = movie.Genres.Select(x => x.GenreId).ToHashSet();
        var genresToRemove = movie.Genres.Where(x => !existingGenreIds.Contains(x.GenreId)).ToList();
        var genresToAdd = genreIds
            .Where(id => !currentGenreIds.Contains(id))
            .Select(id => MovieGenre.New(movie.Id, id))
            .ToList();

        if (genresToRemove.Count > 0)
        {
            await movieRepository.RemoveGenres(genresToRemove, cancellationToken);
        }

        if (genresToAdd.Count > 0)
        {
            await movieRepository.AddGenres(genresToAdd, cancellationToken);
        }

        var updated = await movieRepository.GetById(movie.Id, cancellationToken);
        return updated.IfNone(movie);
    }
}