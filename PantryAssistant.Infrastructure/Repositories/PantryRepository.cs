using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;
using PantryAssistant.Domain.Entities;
using PantryAssistant.Domain.Interfaces;
using PantryAssistant.Infrastructure.Data;

namespace PantryAssistant.Infrastructure.Repositories
{
    public class PantryRepository : Repository<PantryItem>, IPantryRepository
    {
        public PantryRepository(PantryContext context) : base(context) { }

        public async Task<IEnumerable<PantryItem>> GetUserPantryAsync(string userId)
        {
            return await _context.PantryItems
                .Include(p => p.Ingredient)
                    .ThenInclude(i => i.Category)
                .Where(p => p.UserId == userId)
                .OrderBy(p => p.ExpirationDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<PantryItem>> GetExpiringItemsAsync(string userId, int days)
        {
            var expiringDate = DateTime.UtcNow.AddDays(days);

            return await _context.PantryItems
                .Include(p => p.Ingredient)
                .Where(p => p.UserId == userId && p.ExpirationDate <= expiringDate)
                .OrderBy(p => p.ExpirationDate)
                .ToListAsync();
        }
    }
}
