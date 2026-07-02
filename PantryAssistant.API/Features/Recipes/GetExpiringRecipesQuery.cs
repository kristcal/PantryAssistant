using MediatR;
using PantryAssistant.API.DTOs.Recipe;
using PantryAssistant.Domain.Interfaces;

namespace PantryAssistant.API.Features.Recipes
{
    public record GetExpiringRecipesQuery(string UserId, int Days) : IRequest<IEnumerable<RecipeDto>>;

    public class GetExpiringRecipesHandler : IRequestHandler<GetExpiringRecipesQuery, IEnumerable<RecipeDto>>
    {
        private readonly IUnitOfWork _uow;

        public GetExpiringRecipesHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<IEnumerable<RecipeDto>> Handle(GetExpiringRecipesQuery request, CancellationToken cancellationToken)
        {
            var recipes = await _uow.Recipes.GetRecipesUsingExpiringIngredientsAsync(request.UserId, request.Days);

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