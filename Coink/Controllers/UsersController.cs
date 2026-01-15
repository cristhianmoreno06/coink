using Coink.Contracts;
using Coink.Services;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace Coink.Controllers;

[ApiController]
[Route("api/users")]
public sealed class UsersController(
    UserService service,
    IValidator<CreateUserRequest> validator) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(CreateUserResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<CreateUserResponse>> Create(
        [FromBody] CreateUserRequest request,
        CancellationToken ct)
    {
        var validation = await validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            var errors = validation.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.ErrorMessage).ToArray()
                );

            var problemDetails = new ValidationProblemDetails(errors)
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Validación fallida",
                Detail = "Revisa los campos y vuelve a intentar.",
                Instance = HttpContext.Request.Path
            };

            return BadRequest(problemDetails);
        }

        var userId = await service.CreateUserAsync(request, ct);
        return Created(string.Empty, new CreateUserResponse(userId));
    }
}