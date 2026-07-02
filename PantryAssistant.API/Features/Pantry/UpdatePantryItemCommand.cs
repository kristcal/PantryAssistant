using MediatR;
using PantryAssistant.Domain.Interfaces;

namespace PantryAssistant.API.Features.Pantry
{
    public record UpdatePantryItemCommand(int Id, string UserId, decimal Quantity, DateTime ExpirationDate) : IRequest<bool>;

    public class UpdatePantryItemHandler : IRequestHandler<UpdatePantryItemCommand, bool>
    {
        private readonly IUnitOfWork _uow;

        public UpdatePantryItemHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<bool> Handle(UpdatePantryItemCommand request, CancellationToken cancellationToken)
        {
            var item = await _uow.PantryItems.GetByIdAsync(request.Id);

            if (item == null || item.UserId != request.UserId)
                return false;

            item.Quantity = request.Quantity;
            item.ExpirationDate = request.ExpirationDate;

            _uow.PantryItems.Update(item);
            await _uow.SaveChangesAsync();

            return true;
        }
    }
}