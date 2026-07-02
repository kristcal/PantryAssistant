using PantryAssistant.Domain.Entities;

namespace PantryAssistant.Domain.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IRecipeRepository Recipes { get; }
        IPantryRepository PantryItems { get; }
        IRepository<Ingredient> Ingredients { get; }
        IRepository<IngredientCategory> IngredientCategories { get; }
        IRepository<RecipeCategory> RecipeCategories { get; }
        Task<int> SaveChangesAsync();
    }
}