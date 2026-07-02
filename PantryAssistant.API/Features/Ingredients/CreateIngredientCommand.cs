using MediatR;
using PantryAssistant.API.DTOs.Ingredient;
using PantryAssistant.Domain.Entities;
using PantryAssistant.Domain.Interfaces;

namespace PantryAssistant.API.Features.Ingredients
{
    public record CreateIngredientCommand(string Name, string Unit, int CategoryId) : IRequest<IngredientDto>;

    public class CreateIngredientHandler : IRequestHandler<CreateIngredientCommand, IngredientDto>
    {
        private readonly IUnitOfWork _uow;

        public CreateIngredientHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<IngredientDto> Handle(CreateIngredientCommand request, CancellationToken cancellationToken)
        {
            var ingredient = new Ingredient
            {
                Name = request.Name,
                Unit = request.Unit,
                CategoryId = request.CategoryId
            };

            await _uow.Ingredients.AddAsync(ingredient);
            await _uow.SaveChangesAsync();

            return new IngredientDto
            {
                Id = ingredient.Id,
                Name = ingredient.Name,
                Unit = ingredient.Unit
            };
        }
    }
}