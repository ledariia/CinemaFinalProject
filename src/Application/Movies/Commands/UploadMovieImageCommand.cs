using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Application.Movies.Exceptions;
using Domain.Movies;
using LanguageExt;
using MediatR;

namespace Application.Movies.Commands;

public record UploadMovieImageCommand : IRequest<Either<MovieException, MovieImage>>
{
    public required Guid MovieId { get; init; }
    public required string OriginalName { get; init; }
    public required Stream FileStream { get; init; }
    public required long FileSize { get; init; }
}

public class UploadMovieImageCommandHandler(
    IMovieRepository movieRepository,
    IFileStorage fileStorage)
    : IRequestHandler<UploadMovieImageCommand, Either<MovieException, MovieImage>>
{
    public async Task<Either<MovieException, MovieImage>> Handle(
        UploadMovieImageCommand request,
        CancellationToken cancellationToken)
    {
        var movieId = new MovieId(request.MovieId);
        var existingMovie = await movieRepository.GetById(movieId, cancellationToken);

        return await existingMovie.Match<Task<Either<MovieException, MovieImage>>>(
            m => UploadAndSave(m, request, cancellationToken),
            () => Task.FromResult<Either<MovieException, MovieImage>>(new MovieNotFoundException(movieId)));
    }

    private async Task<Either<MovieException, MovieImage>> UploadAndSave(
        Movie movie,
        UploadMovieImageCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var imageId = MovieImageId.New();
            var extension = Path.GetExtension(request.OriginalName);
            var storagePath = $"{movie.Id}/{imageId}{extension}";

            await fileStorage.UploadAsync(request.FileStream, storagePath, cancellationToken);

            var image = MovieImage.New(imageId, request.OriginalName, movie.Id);
            return await movieRepository.AddImage(image, cancellationToken);
        }
        catch (Exception exception)
        {
            return new UnhandledMovieException(movie.Id, exception);
        }
    }
}