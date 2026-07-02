using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PantryAssistant.API.Features.Recipes;
using System.Security.Claims;

namespace PantryAssistant.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class RecipesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public RecipesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        private string GetUserId() =>
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetAllRecipesQuery());
            return Ok(result);
        }

        [HttpGet("available")]
        public async Task<IActionResult> GetAvailable()
        {
            var result = await _mediator.Send(new GetAvailableRecipesQuery(GetUserId()));
            return Ok(result);
        }

        [HttpGet("almost-available")]
        public async Task<IActionResult> GetAlmostAvailable([FromQuery] int maxMissing = 2)
        {
            var result = await _mediator.Send(new GetAlmostAvailableRecipesQuery(GetUserId(), maxMissing));
            return Ok(result);
        }

        [HttpGet("use-expiring")]
        public async Task<IActionResult> GetExpiringRecipes([FromQuery] int days = 3)
        {
            var result = await _mediator.Send(new GetExpiringRecipesQuery(GetUserId(), days));
            return Ok(result);
        }
    }
}