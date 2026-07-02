using PantryAssistant.Domain.Interfaces;

namespace PantryAssistant.API.Services
{
    public class ExpirationCheckService
    {
        private readonly IUnitOfWork _uow;
        private readonly ILogger<ExpirationCheckService> _logger;

        public ExpirationCheckService(IUnitOfWork uow, ILogger<ExpirationCheckService> logger)
        {
            _uow = uow;
            _logger = logger;
        }

        public async Task CheckExpiringIngredients()
        {
            var allItems = await _uow.PantryItems.GetAllAsync();
            var expiringDate = DateTime.UtcNow.AddDays(3);

            var expiringItems = allItems
                .Where(p => p.ExpirationDate <= expiringDate)
                .ToList();

            foreach (var item in expiringItems)
            {
                _logger.LogWarning(
                    "Sastojak {IngredientId} korisnika {UserId} istice {ExpirationDate}!",
                    item.IngredientId, item.UserId, item.ExpirationDate.ToString("dd.MM.yyyy"));
            }

            _logger.LogInformation(
                "Hangfire job zavrsen. Pronadjeno {Count} namirnica kojima istice rok.",
                expiringItems.Count);
        }
    }
}