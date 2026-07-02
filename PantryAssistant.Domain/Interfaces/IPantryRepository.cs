using System;
using System.Collections.Generic;
using System.Text;

using PantryAssistant.Domain.Entities;

namespace PantryAssistant.Domain.Interfaces
{
    public interface IPantryRepository : IRepository<PantryItem>
    {
        Task<IEnumerable<PantryItem>> GetUserPantryAsync(string userId);
        Task<IEnumerable<PantryItem>> GetExpiringItemsAsync(string userId, int days);
    }
}