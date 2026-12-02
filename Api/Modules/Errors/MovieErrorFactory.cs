using Application.Movies.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Modules.Errors;

public static class MovieErrorFactory
{
    public static ObjectResult ToObjectResult(this MovieException error)
    {
        return new ObjectResult(error.Message)
        {
            StatusCode = error switch
            {
                MovieAlreadyExistsException => StatusCodes.Status409Conflict,
                MovieNotFoundException => StatusCodes.Status404NotFound,
                MovieGenresNotFoundException => StatusCodes.Status404NotFound,
                UnhandledMovieException => StatusCodes.Status500InternalServerError,
                _ => throw new NotImplementedException("Movie error handler does not implemented")
            }
        };
    }
}