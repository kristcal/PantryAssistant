using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PantryAssistant.API.DTOs.Pantry;
using PantryAssistant.API.Features.Pantry;
using System.Security.Claims;

namespace PantryAssistant.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PantryController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PantryController(IMediator mediator)
        {
            _mediator = mediator;
        }

        private string GetUserId() =>
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

        [HttpGet]
        public async Task<IActionResult> GetMyPantry()
        {
            var result = await _mediator.Send(new GetUserPantryQuery(GetUserId()));
            return Ok(result);
        }

        [HttpGet("expiring")]
        public async Task<IActionResult> GetExpiring([FromQuery] int days = 3)
        {
            var result = await _mediator.Send(new GetExpiringItemsQuery(GetUserId(), days));
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] CreatePantryItemRequest request)
        {
            var result = await _mediator.Send(new AddPantryItemCommand(
                GetUserId(), request.IngredientId, request.Quantity, request.ExpirationDate));
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdatePantryItemRequest request)
        {
            var result = await _mediator.Send(new UpdatePantryItemCommand(
                id, GetUserId(), request.Quantity, request.ExpirationDate));

            if (!result) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _mediator.Send(new DeletePantryItemCommand(id, GetUserId()));

            if (!result) return NotFound();
            return NoContent();
        }
    }
}