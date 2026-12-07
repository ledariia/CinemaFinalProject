using System.Net;
using System.Net.Http.Json;
using WebApplication1.Dtos;
using Api.Tests.Integration.Common;
using Domain.Genres;
using Microsoft.EntityFrameworkCore;

namespace Api.Tests.Integration.Genres;

public class GenresControllerTests(IntegrationTestWebFactory factory) : BaseIntegrationTest(factory)
{
    [Fact]
    public async Task ShouldCreateGenre()
    {
        var request = new CreateGenreDto("Sci-Fi");

        var response = await Client.PostAsJsonAsync("genres", request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var created = await response.Content.ReadFromJsonAsync<GenreDto>();
        Assert.NotNull(created);
        Assert.Equal("Sci-Fi", created.Name);

        var dbGenre = await Context.Genres
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == new GenreId(created.Id));
        Assert.NotNull(dbGenre);
        Assert.Equal("Sci-Fi", dbGenre.Name);
    }

    [Fact]
    public async Task ShouldNotCreateGenreBecauseDuplicateName()
    {
        var existing = Genre.New(GenreId.New(), "Action");
        await Context.Genres.AddAsync(existing);
        await Context.SaveChangesAsync();

        var request = new CreateGenreDto("Action");

        var response = await Client.PostAsJsonAsync("genres", request);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task ShouldNotCreateGenreBecauseInvalidData()
    {
        var request = new CreateGenreDto(string.Empty);

        var response = await Client.PostAsJsonAsync("genres", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task ShouldGetGenreById()
    {
        var genre = Genre.New(GenreId.New(), "Drama");
        await Context.Genres.AddAsync(genre);
        await Context.SaveChangesAsync();

        var response = await Client.GetAsync($"genres/{genre.Id.Value}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var dto = await response.Content.ReadFromJsonAsync<GenreDto>();
        Assert.NotNull(dto);
        Assert.Equal(genre.Id.Value, dto.Id);
        Assert.Equal("Drama", dto.Name);
    }

    [Fact]
    public async Task ShouldReturnNotFoundWhenGenreDoesNotExist()
    {
        var response = await Client.GetAsync($"genres/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}