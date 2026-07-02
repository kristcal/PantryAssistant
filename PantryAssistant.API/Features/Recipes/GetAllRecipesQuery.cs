using MediatR;
using PantryAssistant.API.DTOs.Recipe;
using PantryAssistant.Domain.Interfaces;

namespace PantryAssistant.API.Features.Recipes
{
    public record GetAllRecipesQuery() : IRequest<IEnumerable<RecipeDto>>;

    public class GetAllRecipesHandler : IRequestHandler<GetAllRecipesQuery, IEnumerable<RecipeDto>>
    {
        private readonly IUnitOfWork _uow;

        public GetAllRecipesHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<IEnumerable<RecipeDto>> Handle(GetAllRecipesQuery request, CancellationToken cancellationToken)
        {
            var recipes = await _uow.Recipes.GetAllAsync();

            return recipes.Select(r => new RecipeDto
            {
                Id = r.Id,
                Name = r.Name,
                Description = r.Description,
                Instructions = r.Instructions,
                CategoryName = r.Category?.Name ?? string.Empty
            });
        }
    }
}