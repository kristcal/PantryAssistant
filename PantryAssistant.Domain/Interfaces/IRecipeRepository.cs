using System;
using System.Collections.Generic;
using System.Text;

using PantryAssistant.Domain.Entities;

namespace PantryAssistant.Domain.Interfaces
{
    public interface IRecipeRepository : IRepository<Recipe>
    {
        Task<IEnumerable<Recipe>> GetAvailableRecipesAsync(string userId);
        Task<IEnumerable<Recipe>> GetAlmostAvailableRecipesAsync(string userId, int maxMissing);
        Task<IEnumerable<Recipe>> GetRecipesUsingExpiringIngredientsAsync(string userId, int days);
        Task<Recipe?> GetRecipeWithIngredientsAsync(int id);
    }
}
