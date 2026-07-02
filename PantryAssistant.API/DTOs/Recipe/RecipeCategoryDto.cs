namespace PantryAssistant.API.DTOs.Recipe
{
    public class RecipeCategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class CreateRecipeCategoryRequest
    {
        public string Name { get; set; } = string.Empty;
    }
}