using Api.Contracts;
using Application.UseCases;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/users/{userId}/cards/{cardNumber}/allowed-actions")]
public class AllowedActionsController : ControllerBase
{
    private readonly GetAllowedActionsHandler _handler;

    public AllowedActionsController(GetAllowedActionsHandler handler)
    {
        _handler = handler;
    }

    [HttpGet]
    [ProducesResponseType(typeof(GetAllowedActionsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Get(
        [FromRoute] string userId,
        [FromRoute] string cardNumber)
    {
        if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(cardNumber))
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid input",
                Detail = "UserId and CardNumber must be provided."
            });
        }

        var result = await _handler.Handle(
            new GetAllowedActionsQuery(userId, cardNumber));

        if (result is null)
        {
            return NotFound(new ProblemDetails
            {
                Title = "Card not found",
                Detail = $"Card '{cardNumber}' for user '{userId}' was not found."
            });
        }

        var response = new GetAllowedActionsResponse(
            result.CardNumber,
            result.AllowedActions);

        return Ok(response);
    }
}