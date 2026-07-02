using MediatR;
using PantryAssistant.API.DTOs.Ingredient;
using PantryAssistant.Domain.Interfaces;

namespace PantryAssistant.API.Features.Ingredients
{
    public record GetAllIngredientsQuery() : IRequest<IEnumerable<IngredientDto>>;

    public class GetAllIngredientsHandler : IRequestHandler<GetAllIngredientsQuery, IEnumerable<IngredientDto>>
    {
        private readonly IUnitOfWork _uow;

        public GetAllIngredientsHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<IEnumerable<IngredientDto>> Handle(GetAllIngredientsQuery request, CancellationToken cancellationToken)
        {
            var ingredients = await _uow.Ingredients.GetAllAsync();

            return ingredients.Select(i => new IngredientDto
            {
                Id = i.Id,
                Name = i.Name,
                Unit = i.Unit
            });
        }
    }
}
