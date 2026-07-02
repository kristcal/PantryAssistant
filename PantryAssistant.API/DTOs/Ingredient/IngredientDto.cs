namespace PantryAssistant.API.DTOs.Ingredient
{
    public class IngredientDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
    }

    public class CreateIngredientRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public int CategoryId { get; set; }
    }

    public class IngredientCategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class CreateIngredientCategoryRequest
    {
        public string Name { get; set; } = string.Empty;
    }
}