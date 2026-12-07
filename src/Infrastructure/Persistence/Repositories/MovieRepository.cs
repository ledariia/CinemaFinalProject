using System.Data;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Movies;
using LanguageExt;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Infrastructure.Persistence.Repositories;

public class MovieRepository(ApplicationDbContext context) : IMovieRepository, IMovieQueries
{
    public async Task<IReadOnlyList<Movie>> GetAll(CancellationToken cancellationToken)
    {
        return await context.Movies
            .AsNoTracking()
            .Include(x => x.Genres)
            .ThenInclude(x => x.Genre)
            .Include(x => x.Images)
            .ToListAsync(cancellationToken);
    }

    public async Task<Option<Movie>> GetById(MovieId id, CancellationToken cancellationToken)
    {
        var entity = await context.Movies
            .Include(x => x.Genres)
                .ThenInclude(x => x.Genre)
            .Include(x => x.Images)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity is null ? Option<Movie>.None : Option<Movie>.Some(entity);
    }

    public async Task<Option<Movie>> GetByTitle(string title, CancellationToken cancellationToken)
    {
        var entity = await context.Movies
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Title == title, cancellationToken);

        return entity is null ? Option<Movie>.None : Option<Movie>.Some(entity);
    }

    public async Task<Movie> Add(Movie movie, CancellationToken cancellationToken)
    {
        await context.Movies.AddAsync(movie, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return movie;
    }

    public async Task<Movie> Update(Movie movie, CancellationToken cancellationToken)
    {
        context.Movies.Update(movie);
        await context.SaveChangesAsync(cancellationToken);
        return movie;
    }

    public async Task<Movie> Delete(Movie movie, CancellationToken cancellationToken)
    {
        context.Movies.Remove(movie);
        await context.SaveChangesAsync(cancellationToken);
        return movie;
    }

    public async Task AddGenres(IEnumerable<MovieGenre> movieGenres, CancellationToken cancellationToken)
    {
        await context.MovieGenres.AddRangeAsync(movieGenres, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveGenres(IEnumerable<MovieGenre> movieGenres, CancellationToken cancellationToken)
    {
        context.MovieGenres.RemoveRange(movieGenres);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<MovieImage> AddImage(MovieImage movieImage, CancellationToken cancellationToken)
    {
        await context.MovieImages.AddAsync(movieImage, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return movieImage;
    }

    public async Task<IDbTransaction> BeginTransaction(CancellationToken cancellationToken)
    {
        var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        return transaction.GetDbTransaction();
    }
}