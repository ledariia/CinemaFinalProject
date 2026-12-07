using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using WebApplication1.Dtos;
using Api.Tests.Integration.Common;
using Domain.Genres;
using Domain.Movies;
using Microsoft.EntityFrameworkCore;

namespace Api.Tests.Integration.Movies;

public class MoviesControllerTests(IntegrationTestWebFactory factory) : BaseIntegrationTest(factory)
{
    [Fact]
    public async Task ShouldGetAllMovies()
    {
        var genre = Genre.New(GenreId.New(), "Thriller");
        var movie = Movie.New(MovieId.New(), "Inception", "Dream heist", new MovieDetails("Nolan", "USA", 148));
        var movieGenre = MovieGenre.New(movie.Id, genre.Id);

        await Context.Genres.AddAsync(genre);
        await Context.Movies.AddAsync(movie);
        await Context.MovieGenres.AddAsync(movieGenre);
        await Context.SaveChangesAsync();

        var response = await Client.GetAsync("movies");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var movies = await response.Content.ReadFromJsonAsync<List<MovieDto>>();
        Assert.NotNull(movies);
        Assert.Single(movies);
        Assert.Equal("Inception", movies[0].Title);
        Assert.Single(movies[0].Genres);
        Assert.Equal("Thriller", movies[0].Genres[0].Name);
    }

    [Fact]
    public async Task ShouldCreateMovie()
    {
        var genre = Genre.New(GenreId.New(), "Sci-Fi");
        await Context.Genres.AddAsync(genre);
        await Context.SaveChangesAsync();

        var request = new CreateMovieDto(
            "Interstellar",
            "Space exploration",
            new MovieDetailsDto("Christopher Nolan", "USA", 169),
            [genre.Id.Value]);

        var response = await Client.PostAsJsonAsync("movies", request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var created = await response.Content.ReadFromJsonAsync<MovieDto>();
        Assert.NotNull(created);
        Assert.Equal("Interstellar", created.Title);
        Assert.Single(created.Genres);
        Assert.Single(Factory.EmailService.SentEmails);

        var dbMovie = await Context.Movies
            .AsNoTracking()
            .Include(x => x.Genres)
            .FirstOrDefaultAsync(x => x.Id == new MovieId(created.Id));
        Assert.NotNull(dbMovie);
        Assert.Single(dbMovie.Genres);
    }

    [Fact]
    public async Task ShouldNotCreateMovieBecauseDuplicateTitle()
    {
        var genre = Genre.New(GenreId.New(), "Action");
        var movie = Movie.New(MovieId.New(), "The Matrix", "Virtual reality", null);
        await Context.Genres.AddAsync(genre);
        await Context.Movies.AddAsync(movie);
        await Context.SaveChangesAsync();

        var request = new CreateMovieDto("The Matrix", "Another description", null, [genre.Id.Value]);

        var response = await Client.PostAsJsonAsync("movies", request);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task ShouldNotCreateMovieBecauseInvalidData()
    {
        var request = new CreateMovieDto("A", "", null, []);

        var response = await Client.PostAsJsonAsync("movies", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task ShouldNotCreateMovieBecauseGenreNotFound()
    {
        var request = new CreateMovieDto("Dune", "Desert planet", null, [Guid.NewGuid()]);

        var response = await Client.PostAsJsonAsync("movies", request);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task ShouldUpdateMovieAndSyncGenres()
    {
        var genre1 = Genre.New(GenreId.New(), "Adventure");
        var genre2 = Genre.New(GenreId.New(), "Fantasy");
        var movie = Movie.New(MovieId.New(), "Old Title", "Old Description", null);
        var movieGenre = MovieGenre.New(movie.Id, genre1.Id);

        await Context.Genres.AddRangeAsync(genre1, genre2);
        await Context.Movies.AddAsync(movie);
        await Context.MovieGenres.AddAsync(movieGenre);
        await Context.SaveChangesAsync();

        var request = new UpdateMovieDto(
            movie.Id.Value,
            "New Title",
            "New Description",
            new MovieDetailsDto("Director", "UK", 120),
            [genre2.Id.Value]);

        var response = await Client.PutAsJsonAsync("movies", request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var updated = await response.Content.ReadFromJsonAsync<MovieDto>();
        Assert.NotNull(updated);
        Assert.Equal("New Title", updated.Title);
        Assert.NotNull(updated.UpdatedAt);
        Assert.Single(updated.Genres);
        Assert.Equal(genre2.Id.Value, updated.Genres[0].Id);

        var dbMovie = await Context.Movies
            .AsNoTracking()
            .Include(x => x.Genres)
            .FirstAsync(x => x.Id == movie.Id);
        Assert.Equal("New Title", dbMovie.Title);
        Assert.Single(dbMovie.Genres);
        Assert.Equal(genre2.Id, dbMovie.Genres.First().GenreId);
    }

    [Fact]
    public async Task ShouldNotUpdateMovieBecauseNotFound()
    {
        var genre = Genre.New(GenreId.New(), "Horror");
        await Context.Genres.AddAsync(genre);
        await Context.SaveChangesAsync();

        var request = new UpdateMovieDto(Guid.NewGuid(), "Ghost", "Spooky story", null, [genre.Id.Value]);

        var response = await Client.PutAsJsonAsync("movies", request);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task ShouldNotUpdateMovieBecauseDuplicateTitle()
    {
        var genre = Genre.New(GenreId.New(), "Comedy");
        var movie1 = Movie.New(MovieId.New(), "Movie One", "Desc One", null);
        var movie2 = Movie.New(MovieId.New(), "Movie Two", "Desc Two", null);

        await Context.Genres.AddAsync(genre);
        await Context.Movies.AddRangeAsync(movie1, movie2);
        await Context.SaveChangesAsync();

        var request = new UpdateMovieDto(movie2.Id.Value, "Movie One", "Updated desc", null, [genre.Id.Value]);

        var response = await Client.PutAsJsonAsync("movies", request);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task ShouldNotUpdateMovieBecauseGenreNotFound()
    {
        var genre = Genre.New(GenreId.New(), "Crime");
        var movie = Movie.New(MovieId.New(), "Original Title", "Original Description", null);
        var movieGenre = MovieGenre.New(movie.Id, genre.Id);

        await Context.Genres.AddAsync(genre);
        await Context.Movies.AddAsync(movie);
        await Context.MovieGenres.AddAsync(movieGenre);
        await Context.SaveChangesAsync();

        var request = new UpdateMovieDto(movie.Id.Value, "Changed Title", "Changed Description", null, [Guid.NewGuid()]);

        var response = await Client.PutAsJsonAsync("movies", request);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

        var dbMovie = await Context.Movies.AsNoTracking().FirstAsync(x => x.Id == movie.Id);
        Assert.Equal("Original Title", dbMovie.Title);
    }

    [Fact]
    public async Task ShouldDeleteMovie()
    {
        var genre = Genre.New(GenreId.New(), "Western");
        var movie = Movie.New(MovieId.New(), "Django", "Western story", null);
        var movieGenre = MovieGenre.New(movie.Id, genre.Id);

        await Context.Genres.AddAsync(genre);
        await Context.Movies.AddAsync(movie);
        await Context.MovieGenres.AddAsync(movieGenre);
        await Context.SaveChangesAsync();

        var response = await Client.DeleteAsync($"movies/{movie.Id.Value}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var dbMovie = await Context.Movies.AsNoTracking().FirstOrDefaultAsync(x => x.Id == movie.Id);
        Assert.Null(dbMovie);

        var dbLinks = await Context.MovieGenres.AsNoTracking().Where(x => x.MovieId == movie.Id).ToListAsync();
        Assert.Empty(dbLinks);
    }

    [Fact]
    public async Task ShouldNotDeleteMovieBecauseNotFound()
    {
        var response = await Client.DeleteAsync($"movies/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task ShouldUploadMovieImage()
    {
        var movie = Movie.New(MovieId.New(), "Avatar", "Pandora world", null);
        await Context.Movies.AddAsync(movie);
        await Context.SaveChangesAsync();

        using var content = new MultipartFormDataContent();
        var fileBytes = new ByteArrayContent([1, 2, 3, 4]);
        fileBytes.Headers.ContentType = MediaTypeHeaderValue.Parse("image/png");
        content.Add(fileBytes, "file", "poster.png");

        var response = await Client.PostAsync($"movies/{movie.Id.Value}/images", content);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var uploaded = await response.Content.ReadFromJsonAsync<MovieImageDto>();
        Assert.NotNull(uploaded);
        Assert.Equal("poster.png", uploaded.OriginalName);
        Assert.Equal(movie.Id.Value, uploaded.MovieId);
        Assert.Single(Factory.FileStorage.UploadedPaths);

        var dbImage = await Context.MovieImages
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == new MovieImageId(uploaded.Id));
        Assert.NotNull(dbImage);
    }

    [Fact]
    public async Task ShouldNotUploadMovieImageBecauseMovieNotFound()
    {
        using var content = new MultipartFormDataContent();
        var fileBytes = new ByteArrayContent([1, 2, 3, 4]);
        fileBytes.Headers.ContentType = MediaTypeHeaderValue.Parse("image/png");
        content.Add(fileBytes, "file", "poster.png");

        var response = await Client.PostAsync($"movies/{Guid.NewGuid()}/images", content);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}