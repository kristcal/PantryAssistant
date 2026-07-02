using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PantryAssistant.Domain.Entities;

namespace PantryAssistant.Infrastructure.Data
{
    public class PantryContext : IdentityDbContext<ApplicationUser>
    {
        public PantryContext(DbContextOptions<PantryContext> options) : base(options) { }

        public DbSet<Recipe> Recipes { get; set; }
        public DbSet<RecipeCategory> RecipeCategories { get; set; }
        public DbSet<Ingredient> Ingredients { get; set; }
        public DbSet<IngredientCategory> IngredientCategories { get; set; }
        public DbSet<RecipeIngredient> RecipeIngredients { get; set; }
        public DbSet<PantryItem> PantryItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<RecipeIngredient>()
                .HasKey(ri => new { ri.RecipeId, ri.IngredientId });

            modelBuilder.Entity<Recipe>()
                .HasOne(r => r.Category)
                .WithMany(c => c.Recipes)
                .HasForeignKey(r => r.CategoryId);

            modelBuilder.Entity<RecipeIngredient>()
                .HasOne(ri => ri.Recipe)
                .WithMany(r => r.RecipeIngredients)
                .HasForeignKey(ri => ri.RecipeId);

            modelBuilder.Entity<RecipeIngredient>()
                .HasOne(ri => ri.Ingredient)
                .WithMany(i => i.RecipeIngredients)
                .HasForeignKey(ri => ri.IngredientId);

            modelBuilder.Entity<Ingredient>()
                .HasOne(i => i.Category)
                .WithMany(c => c.Ingredients)
                .HasForeignKey(i => i.CategoryId);

            modelBuilder.Entity<PantryItem>()
                .HasOne(p => p.Ingredient)
                .WithMany(i => i.PantryItems)
                .HasForeignKey(p => p.IngredientId);

            modelBuilder.Entity<RecipeIngredient>()
                .Property(ri => ri.RequiredQuantity)
                .HasPrecision(10, 2);

            modelBuilder.Entity<PantryItem>()
                .Property(p => p.Quantity)
                .HasPrecision(10, 2);
            SeedData.Seed(modelBuilder);
        }
    }
}
