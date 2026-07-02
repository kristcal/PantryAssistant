using MediatR;
using PantryAssistant.Domain.Interfaces;

namespace PantryAssistant.API.Features.Pantry
{
    public record DeletePantryItemCommand(int Id, string UserId) : IRequest<bool>;

    public class DeletePantryItemHandler : IRequestHandler<DeletePantryItemCommand, bool>
    {
        private readonly IUnitOfWork _uow;

        public DeletePantryItemHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<bool> Handle(DeletePantryItemCommand request, CancellationToken cancellationToken)
        {
            var item = await _uow.PantryItems.GetByIdAsync(request.Id);

            if (item == null || item.UserId != request.UserId)
                return false;

            _uow.PantryItems.Delete(item);
            await _uow.SaveChangesAsync();

            return true;
        }
    }
}