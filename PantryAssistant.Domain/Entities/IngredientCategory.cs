using System;
using System.Collections.Generic;
using System.Text;

namespace PantryAssistant.Domain.Entities
{
    public class IngredientCategory
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public ICollection<Ingredient> Ingredients { get; set; } = new List<Ingredient>();
    }
}
