using System;
using System.Collections.Generic;
using System.Text;

namespace PantryAssistant.Domain.Entities
{
    public class Ingredient
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public int CategoryId { get; set; }

        public IngredientCategory Category { get; set; } = null!;
        public ICollection<RecipeIngredient> RecipeIngredients { get; set; } = new List<RecipeIngredient>();
        public ICollection<PantryItem> PantryItems { get; set; } = new List<PantryItem>();
    }
}
