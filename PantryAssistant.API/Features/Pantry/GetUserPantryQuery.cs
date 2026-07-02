using MediatR;
using PantryAssistant.API.DTOs.Pantry;
using PantryAssistant.Domain.Interfaces;

namespace PantryAssistant.API.Features.Pantry
{
    public record GetUserPantryQuery(string UserId) : IRequest<IEnumerable<PantryItemDto>>;

    public class GetUserPantryHandler : IRequestHandler<GetUserPantryQuery, IEnumerable<PantryItemDto>>
    {
        private readonly IUnitOfWork _uow;

        public GetUserPantryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<IEnumerable<PantryItemDto>> Handle(GetUserPantryQuery request, CancellationToken cancellationToken)
        {
            var items = await _uow.PantryItems.GetUserPantryAsync(request.UserId);

            return items.Select(p => new PantryItemDto
            {
                Id = p.Id,
                IngredientId = p.IngredientId,
                IngredientName = p.Ingredient?.Name ?? string.Empty,
                CategoryName = p.Ingredient?.Category?.Name ?? string.Empty,
                Unit = p.Ingredient?.Unit ?? string.Empty,
                Quantity = p.Quantity,
                ExpirationDate = p.ExpirationDate,
                AddedDate = p.AddedDate
            });
        }
    }
}