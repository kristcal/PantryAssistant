using PantryAssistant.Domain.Entities;
using PantryAssistant.Domain.Interfaces;
using PantryAssistant.Infrastructure.Data;

namespace PantryAssistant.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly PantryContext _context;

        public IRecipeRepository Recipes { get; }
        public IPantryRepository PantryItems { get; }
        public IRepository<Ingredient> Ingredients { get; }
        public IRepository<IngredientCategory> IngredientCategories { get; }
        public IRepository<RecipeCategory> RecipeCategories { get; }

        public UnitOfWork(PantryContext context)
        {
            _context = context;
            Recipes = new RecipeRepository(context);
            PantryItems = new PantryRepository(context);
            Ingredients = new Repository<Ingredient>(context);
            IngredientCategories = new Repository<IngredientCategory>(context);
            RecipeCategories = new Repository<RecipeCategory>(context);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}