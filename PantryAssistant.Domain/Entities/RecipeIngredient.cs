using System;
using System.Collections.Generic;
using System.Text;

namespace PantryAssistant.Domain.Entities
{
    public class RecipeIngredient
    {
        public int RecipeId { get; set; }
        public int IngredientId { get; set; }
        public decimal RequiredQuantity { get; set; }
        public string Unit { get; set; } = string.Empty;
        public Recipe Recipe { get; set; } = null!;
        public Ingredient Ingredient { get; set; } = null!;
    }
}
