using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Repositories;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class ConfigureInfrastructureServices
{
    public static void AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(connectionString)
                .UseSnakeCaseNamingConvention());

        services.AddScoped<ApplicationDbContextInitialiser>();

        services.AddScoped<GenreRepository>();
        services.AddScoped<IGenreRepository>(provider => provider.GetRequiredService<GenreRepository>());
        services.AddScoped<IGenreQueries>(provider => provider.GetRequiredService<GenreRepository>());

        services.AddScoped<MovieRepository>();
        services.AddScoped<IMovieRepository>(provider => provider.GetRequiredService<MovieRepository>());
        services.AddScoped<IMovieQueries>(provider => provider.GetRequiredService<MovieRepository>());

        services.AddScoped<IEmailSendingService, EmailSendingService>();
        services.AddScoped<IFileStorage, FileStorageService>();
    }
}