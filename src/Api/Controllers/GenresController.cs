using WebApplication1.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.Genres.Commands;
using Domain.Genres;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers;

[Route("genres")]
[ApiController]
public class GenresController(ISender sender, IGenreQueries genreQueries) : ControllerBase
{
    [HttpGet("{genreId:guid}")]
    public async Task<ActionResult<GenreDto>> Get(
        [FromRoute] Guid genreId,
        CancellationToken cancellationToken)
    {
        var entity = await genreQueries.GetById(new GenreId(genreId), cancellationToken);

        return entity.Match<ActionResult<GenreDto>>(
            g => GenreDto.FromDomainModel(g),
            () => NotFound());
    }

    [HttpPost]
    public async Task<ActionResult<GenreDto>> Create(
        [FromBody] CreateGenreDto request,
        CancellationToken cancellationToken)
    {
        var input = new CreateGenreCommand
        {
            Name = request.Name
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<GenreDto>>(
            g => GenreDto.FromDomainModel(g),
            e => e.ToObjectResult());
    }
}