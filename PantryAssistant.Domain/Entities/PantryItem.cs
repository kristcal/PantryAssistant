using System;
using System.Collections.Generic;
using System.Text;

namespace PantryAssistant.Domain.Entities
{
    public class PantryItem
    {
        public int Id { get; set; }
        public int IngredientId { get; set; }
        public decimal Quantity { get; set; }
        public DateTime ExpirationDate { get; set; }
        public DateTime AddedDate { get; set; } = DateTime.UtcNow;
        public string UserId { get; set; } = string.Empty;
        public Ingredient Ingredient { get; set; } = null!;
    }
}
