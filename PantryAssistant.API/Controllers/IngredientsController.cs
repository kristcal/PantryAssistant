using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PantryAssistant.API.DTOs.Ingredient;
using PantryAssistant.API.Features.Ingredients;

namespace PantryAssistant.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class IngredientsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public IngredientsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetAllIngredientsQuery());
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateIngredientRequest request)
        {
            var result = await _mediator.Send(new CreateIngredientCommand(
                request.Name, request.Unit, request.CategoryId));
            return Ok(result);
        }
    }
}
