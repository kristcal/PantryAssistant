using MediatR;
using PantryAssistant.API.DTOs.Pantry;
using PantryAssistant.Domain.Entities;
using PantryAssistant.Domain.Interfaces;

namespace PantryAssistant.API.Features.Pantry
{
    public record AddPantryItemCommand(string UserId, int IngredientId, decimal Quantity, DateTime ExpirationDate) : IRequest<PantryItemDto>;

    public class AddPantryItemHandler : IRequestHandler<AddPantryItemCommand, PantryItemDto>
    {
        private readonly IUnitOfWork _uow;

        public AddPantryItemHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<PantryItemDto> Handle(AddPantryItemCommand request, CancellationToken cancellationToken)
        {
            var item = new PantryItem
            {
                UserId = request.UserId,
                IngredientId = request.IngredientId,
                Quantity = request.Quantity,
                ExpirationDate = request.ExpirationDate,
                AddedDate = DateTime.UtcNow
            };

            await _uow.PantryItems.AddAsync(item);
            await _uow.SaveChangesAsync();

            return new PantryItemDto
            {
                Id = item.Id,
                IngredientId = item.IngredientId,
                Quantity = item.Quantity,
                ExpirationDate = item.ExpirationDate,
                AddedDate = item.AddedDate
            };
        }
    }
}