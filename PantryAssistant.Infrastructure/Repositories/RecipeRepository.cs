using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;
using PantryAssistant.Domain.Entities;
using PantryAssistant.Domain.Interfaces;
using PantryAssistant.Infrastructure.Data;

namespace PantryAssistant.Infrastructure.Repositories
{
    public class RecipeRepository : Repository<Recipe>, IRecipeRepository
    {
        public RecipeRepository(PantryContext context) : base(context) { }

        public async Task<Recipe?> GetRecipeWithIngredientsAsync(int id)
        {
            return await _context.Recipes
                .Include(r => r.Category)
                .Include(r => r.RecipeIngredients)
                    .ThenInclude(ri => ri.Ingredient)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<IEnumerable<Recipe>> GetAvailableRecipesAsync(string userId)
        {
            var pantryItems = await _context.PantryItems
                .Where(p => p.UserId == userId)
                .ToListAsync();

            var recipes = await _context.Recipes
                .Include(r => r.Category)
                .Include(r => r.RecipeIngredients)
                    .ThenInclude(ri => ri.Ingredient)
                .ToListAsync();

            // Recept je dostupan ako korisnik ima SVE sastojke u dovoljnoj količini
            return recipes.Where(recipe =>
                recipe.RecipeIngredients.All(ri =>
                    pantryItems.Any(p =>
                        p.IngredientId == ri.IngredientId &&
                        p.Quantity >= ri.RequiredQuantity)));
        }

        public async Task<IEnumerable<Recipe>> GetAlmostAvailableRecipesAsync(string userId, int maxMissing)
        {
            var pantryItems = await _context.PantryItems
                .Where(p => p.UserId == userId)
                .ToListAsync();

            var recipes = await _context.Recipes
                .Include(r => r.Category)
                .Include(r => r.RecipeIngredients)
                    .ThenInclude(ri => ri.Ingredient)
                .ToListAsync();

            // Recepti kojima nedostaje najviše maxMissing sastojaka
            return recipes
                .Select(r => new
                {
                    Recipe = r,
                    MissingCount = r.RecipeIngredients.Count(ri =>
                        !pantryItems.Any(p =>
                            p.IngredientId == ri.IngredientId &&
                            p.Quantity >= ri.RequiredQuantity))
                })
                .Where(x => x.MissingCount > 0 && x.MissingCount <= maxMissing)
                .OrderBy(x => x.MissingCount)
                .Select(x => x.Recipe);
        }

        public async Task<IEnumerable<Recipe>> GetRecipesUsingExpiringIngredientsAsync(string userId, int days)
        {
            var expiringDate = DateTime.UtcNow.AddDays(days);

            var expiringIngredientIds = await _context.PantryItems
                .Where(p => p.UserId == userId && p.ExpirationDate <= expiringDate)
                .Select(p => p.IngredientId)
                .Distinct()
                .ToListAsync();

            return await _context.Recipes
                .Include(r => r.Category)
                .Include(r => r.RecipeIngredients)
                    .ThenInclude(ri => ri.Ingredient)
                .Where(r => r.RecipeIngredients
                    .Any(ri => expiringIngredientIds.Contains(ri.IngredientId)))
                .ToListAsync();
        }
    }
}
