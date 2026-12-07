using Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;

namespace Api.Tests.Integration.Common;

public abstract class BaseIntegrationTest : IClassFixture<IntegrationTestWebFactory>, IAsyncLifetime
{
    private readonly IServiceScope _scope;

    protected readonly IntegrationTestWebFactory Factory;
    protected readonly HttpClient Client;
    protected readonly ApplicationDbContext Context;

    protected BaseIntegrationTest(IntegrationTestWebFactory factory)
    {
        Factory = factory;
        Client = factory.CreateClient();
        _scope = factory.Services.CreateScope();
        Context = _scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    }

    public Task InitializeAsync()
    {
        Factory.EmailService.SentEmails.Clear();
        Factory.FileStorage.UploadedPaths.Clear();
        return Task.CompletedTask;
    }

    public async Task DisposeAsync()
    {
        await Context.MovieImages.ExecuteDeleteAsync();
        await Context.MovieGenres.ExecuteDeleteAsync();
        await Context.Movies.ExecuteDeleteAsync();
        await Context.Genres.ExecuteDeleteAsync();
        _scope.Dispose();
    }
}