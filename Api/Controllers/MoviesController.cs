using WebApplication1.Dtos;
using WebApplication1.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.Movies.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Dtos;
using WebApplication1.Modules.Errors;

namespace WebApplication1.Controllers;

[Route("movies")]
[ApiController]
public class MoviesController(ISender sender, IMovieQueries movieQueries) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MovieDto>>> GetAll(CancellationToken cancellationToken)
    {
        var movies = await movieQueries.GetAll(cancellationToken);
        return movies.Select(MovieDto.FromDomainModel).ToList();
    }

    [HttpPost]
    public async Task<ActionResult<MovieDto>> Create(
        [FromBody] CreateMovieDto request,
        CancellationToken cancellationToken)
    {
        var input = new CreateMovieCommand
        {
            Title = request.Title,
            Description = request.Description,
            Details = request.Details?.ToDomainModel(),
            GenreIds = request.GenreIds
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<MovieDto>>(
            m => MovieDto.FromDomainModel(m),
            e => e.ToObjectResult());
    }

    [HttpPut]
    public async Task<ActionResult<MovieDto>> Update(
        [FromBody] UpdateMovieDto request,
        CancellationToken cancellationToken)
    {
        var input = new UpdateMovieCommand
        {
            MovieId = request.Id,
            Title = request.Title,
            Description = request.Description,
            Details = request.Details?.ToDomainModel(),
            GenreIds = request.GenreIds
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<MovieDto>>(
            m => MovieDto.FromDomainModel(m),
            e => e.ToObjectResult());
    }

    [HttpDelete("{movieId:guid}")]
    public async Task<ActionResult<MovieDto>> Delete(
        [FromRoute] Guid movieId,
        CancellationToken cancellationToken)
    {
        var input = new DeleteMovieCommand
        {
            MovieId = movieId
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<MovieDto>>(
            m => MovieDto.FromDomainModel(m),
            e => e.ToObjectResult());
    }
}