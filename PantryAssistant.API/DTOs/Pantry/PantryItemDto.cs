namespace PantryAssistant.API.DTOs.Pantry
{
    public class PantryItemDto
    {
        public int Id { get; set; }
        public int IngredientId { get; set; }
        public string IngredientName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public DateTime ExpirationDate { get; set; }
        public DateTime AddedDate { get; set; }
        public int DaysUntilExpiration => (ExpirationDate.Date - DateTime.UtcNow.Date).Days;
    }

    public class CreatePantryItemRequest
    {
        public int IngredientId { get; set; }
        public decimal Quantity { get; set; }
        public DateTime ExpirationDate { get; set; }
    }

    public class UpdatePantryItemRequest
    {
        public decimal Quantity { get; set; }
        public DateTime ExpirationDate { get; set; }
    }
}