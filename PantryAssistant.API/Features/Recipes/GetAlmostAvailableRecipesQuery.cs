using MediatR;
using PantryAssistant.API.DTOs.Recipe;
using PantryAssistant.Domain.Interfaces;

namespace PantryAssistant.API.Features.Recipes
{
    public record GetAlmostAvailableRecipesQuery(string UserId, int MaxMissing) : IRequest<IEnumerable<RecipeDto>>;

    public class GetAlmostAvailableRecipesHandler : IRequestHandler<GetAlmostAvailableRecipesQuery, IEnumerable<RecipeDto>>
    {
        private readonly IUnitOfWork _uow;

        public GetAlmostAvailableRecipesHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<IEnumerable<RecipeDto>> Handle(GetAlmostAvailableRecipesQuery request, CancellationToken cancellationToken)
        {
            var recipes = await _uow.Recipes.GetAlmostAvailableRecipesAsync(request.UserId, request.MaxMissing);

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