using MediatR;
using PantryAssistant.API.DTOs.Recipe;
using PantryAssistant.Domain.Interfaces;
using System.Security.Claims;

namespace PantryAssistant.API.Features.Recipes
{
    public record GetAvailableRecipesQuery(string UserId) : IRequest<IEnumerable<RecipeDto>>;

    public class GetAvailableRecipesHandler : IRequestHandler<GetAvailableRecipesQuery, IEnumerable<RecipeDto>>
    {
        private readonly IUnitOfWork _uow;

        public GetAvailableRecipesHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<IEnumerable<RecipeDto>> Handle(GetAvailableRecipesQuery request, CancellationToken cancellationToken)
        {
            var recipes = await _uow.Recipes.GetAvailableRecipesAsync(request.UserId);

            return recipes.Select(r => new RecipeDto
            {
                Id = r.Id,
                Name = r.Name,
                Description = r.Description,
                Instructions = r.Instructions,
                CategoryName = r.Category?.Name ?? string.Empty,
                Ingredients = r.RecipeIngredients.Select(ri => new RecipeIngredientDto
                {
                    IngredientName = ri.Ingredient?.Name ?? string.Empty,
                    RequiredQuantity = ri.RequiredQuantity,
                    Unit = ri.Unit
                }).ToList()
            });
        }
    }
}