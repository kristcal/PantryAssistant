using MediatR;
using PantryAssistant.API.DTOs.Pantry;
using PantryAssistant.Domain.Interfaces;

namespace PantryAssistant.API.Features.Pantry
{
    public record GetExpiringItemsQuery(string UserId, int Days) : IRequest<IEnumerable<PantryItemDto>>;

    public class GetExpiringItemsHandler : IRequestHandler<GetExpiringItemsQuery, IEnumerable<PantryItemDto>>
    {
        private readonly IUnitOfWork _uow;

        public GetExpiringItemsHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<IEnumerable<PantryItemDto>> Handle(GetExpiringItemsQuery request, CancellationToken cancellationToken)
        {
            var items = await _uow.PantryItems.GetExpiringItemsAsync(request.UserId, request.Days);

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