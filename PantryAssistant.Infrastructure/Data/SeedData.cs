using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;
using PantryAssistant.Domain.Entities;

namespace PantryAssistant.Infrastructure.Data
{
    public static class SeedData
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            // Ingredient Categories
            modelBuilder.Entity<IngredientCategory>().HasData(
                new IngredientCategory { Id = 1, Name = "Mlečni proizvodi" },
                new IngredientCategory { Id = 2, Name = "Žitarice" },
                new IngredientCategory { Id = 3, Name = "Voće" },
                new IngredientCategory { Id = 4, Name = "Povrće" },
                new IngredientCategory { Id = 5, Name = "Meso i jaja" },
                new IngredientCategory { Id = 6, Name = "Začini i ulja" }
            );

            // Ingredients
            modelBuilder.Entity<Ingredient>().HasData(
                new Ingredient { Id = 1, Name = "Mleko", Unit = "ml", CategoryId = 1 },
                new Ingredient { Id = 2, Name = "Jaje", Unit = "kom", CategoryId = 5 },
                new Ingredient { Id = 3, Name = "Brašno", Unit = "g", CategoryId = 2 },
                new Ingredient { Id = 4, Name = "Šećer", Unit = "g", CategoryId = 2 },
                new Ingredient { Id = 5, Name = "Puter", Unit = "g", CategoryId = 1 },
                new Ingredient { Id = 6, Name = "So", Unit = "g", CategoryId = 6 },
                new Ingredient { Id = 7, Name = "Banana", Unit = "kom", CategoryId = 3 },
                new Ingredient { Id = 8, Name = "Jogurt", Unit = "ml", CategoryId = 1 },
                new Ingredient { Id = 9, Name = "Paradajz", Unit = "kom", CategoryId = 4 },
                new Ingredient { Id = 10, Name = "Krastavac", Unit = "kom", CategoryId = 4 },
                new Ingredient { Id = 11, Name = "Luk", Unit = "kom", CategoryId = 4 },
                new Ingredient { Id = 12, Name = "Beli luk", Unit = "češanj", CategoryId = 4 },
                new Ingredient { Id = 13, Name = "Ulje", Unit = "ml", CategoryId = 6 },
                new Ingredient { Id = 14, Name = "Pirinač", Unit = "g", CategoryId = 2 },
                new Ingredient { Id = 15, Name = "Testenina", Unit = "g", CategoryId = 2 },
                new Ingredient { Id = 16, Name = "Sir", Unit = "g", CategoryId = 1 },
                new Ingredient { Id = 17, Name = "Pavlaka", Unit = "ml", CategoryId = 1 },
                new Ingredient { Id = 18, Name = "Pileće meso", Unit = "g", CategoryId = 5 },
                new Ingredient { Id = 19, Name = "Jabuka", Unit = "kom", CategoryId = 3 },
                new Ingredient { Id = 20, Name = "Limun", Unit = "kom", CategoryId = 3 }
            );

            // Recipe Categories
            modelBuilder.Entity<RecipeCategory>().HasData(
                new RecipeCategory { Id = 1, Name = "Doručak" },
                new RecipeCategory { Id = 2, Name = "Ručak" },
                new RecipeCategory { Id = 3, Name = "Večera" },
                new RecipeCategory { Id = 4, Name = "Deserti" },
                new RecipeCategory { Id = 5, Name = "Grickalice" }
            );

            // Recipes
            modelBuilder.Entity<Recipe>().HasData(
                new Recipe { Id = 1, Name = "Palačinke", Description = "Klasične palačinke", Instructions = "Pomešaj brašno, jaja i mleko. Peći na tiganju.", CategoryId = 1 },
                new Recipe { Id = 2, Name = "Omlet", Description = "Brz i lagan omlet", Instructions = "Umutiti jaja, dodati so, peći na puteru.", CategoryId = 1 },
                new Recipe { Id = 3, Name = "Banana smoothie", Description = "Osvežavajući smoothie", Instructions = "Blendirati bananu sa jogurtom i mlekom.", CategoryId = 5 },
                new Recipe { Id = 4, Name = "Proja", Description = "Domaća proja", Instructions = "Pomešaj brašno, jaja, so i mleko. Peći 30 minuta.", CategoryId = 2 },
                new Recipe { Id = 5, Name = "Šopska salata", Description = "Sveža letnja salata", Instructions = "Iseckati paradajz, krastavac i luk. Dodati sir i ulje.", CategoryId = 5 },
                new Recipe { Id = 6, Name = "Pirinač sa povrćem", Description = "Lak obrok sa pirinčem", Instructions = "Propržiti luk i beli luk na ulju, dodati pirinač i vodu. Kuvati 20 minuta.", CategoryId = 2 },
                new Recipe { Id = 7, Name = "Testenina sa pavlakom", Description = "Kremasta testenina", Instructions = "Skuvati testeninu, pomešati sa pavlakom, sirom i solju.", CategoryId = 3 },
                new Recipe { Id = 8, Name = "Pileća supa", Description = "Domaća pileća supa", Instructions = "Kuvati pileće meso sa povrćem 45 minuta. Dodati so po ukusu.", CategoryId = 2 },
                new Recipe { Id = 9, Name = "Jabukova pita", Description = "Domaća pita sa jabukama", Instructions = "Napraviti testo od brašna, jaja i putera. Fil od jabuka i šećera. Peći 40 minuta.", CategoryId = 4 },
                new Recipe { Id = 10, Name = "Limunade", Description = "Osvežavajuća limunade", Instructions = "Istisnuti limun, dodati šećer i vodu. Promešati.", CategoryId = 5 }
            );

            // RecipeIngredients
            modelBuilder.Entity<RecipeIngredient>().HasData(
                // Palačinke
                new RecipeIngredient { RecipeId = 1, IngredientId = 3, RequiredQuantity = 200, Unit = "g" },
                new RecipeIngredient { RecipeId = 1, IngredientId = 2, RequiredQuantity = 2, Unit = "kom" },
                new RecipeIngredient { RecipeId = 1, IngredientId = 1, RequiredQuantity = 300, Unit = "ml" },
                new RecipeIngredient { RecipeId = 1, IngredientId = 4, RequiredQuantity = 30, Unit = "g" },

                // Omlet
                new RecipeIngredient { RecipeId = 2, IngredientId = 2, RequiredQuantity = 3, Unit = "kom" },
                new RecipeIngredient { RecipeId = 2, IngredientId = 5, RequiredQuantity = 20, Unit = "g" },
                new RecipeIngredient { RecipeId = 2, IngredientId = 6, RequiredQuantity = 5, Unit = "g" },

                // Banana smoothie
                new RecipeIngredient { RecipeId = 3, IngredientId = 7, RequiredQuantity = 2, Unit = "kom" },
                new RecipeIngredient { RecipeId = 3, IngredientId = 8, RequiredQuantity = 200, Unit = "ml" },
                new RecipeIngredient { RecipeId = 3, IngredientId = 1, RequiredQuantity = 100, Unit = "ml" },

                // Proja
                new RecipeIngredient { RecipeId = 4, IngredientId = 3, RequiredQuantity = 300, Unit = "g" },
                new RecipeIngredient { RecipeId = 4, IngredientId = 2, RequiredQuantity = 2, Unit = "kom" },
                new RecipeIngredient { RecipeId = 4, IngredientId = 6, RequiredQuantity = 5, Unit = "g" },
                new RecipeIngredient { RecipeId = 4, IngredientId = 1, RequiredQuantity = 200, Unit = "ml" },

                // Šopska salata
                new RecipeIngredient { RecipeId = 5, IngredientId = 9, RequiredQuantity = 2, Unit = "kom" },
                new RecipeIngredient { RecipeId = 5, IngredientId = 10, RequiredQuantity = 1, Unit = "kom" },
                new RecipeIngredient { RecipeId = 5, IngredientId = 11, RequiredQuantity = 1, Unit = "kom" },
                new RecipeIngredient { RecipeId = 5, IngredientId = 16, RequiredQuantity = 100, Unit = "g" },
                new RecipeIngredient { RecipeId = 5, IngredientId = 13, RequiredQuantity = 30, Unit = "ml" },

                // Pirinač sa povrćem
                new RecipeIngredient { RecipeId = 6, IngredientId = 14, RequiredQuantity = 200, Unit = "g" },
                new RecipeIngredient { RecipeId = 6, IngredientId = 11, RequiredQuantity = 1, Unit = "kom" },
                new RecipeIngredient { RecipeId = 6, IngredientId = 12, RequiredQuantity = 2, Unit = "češanj" },
                new RecipeIngredient { RecipeId = 6, IngredientId = 13, RequiredQuantity = 30, Unit = "ml" },
                new RecipeIngredient { RecipeId = 6, IngredientId = 6, RequiredQuantity = 5, Unit = "g" },

                // Testenina sa pavlakom
                new RecipeIngredient { RecipeId = 7, IngredientId = 15, RequiredQuantity = 250, Unit = "g" },
                new RecipeIngredient { RecipeId = 7, IngredientId = 17, RequiredQuantity = 200, Unit = "ml" },
                new RecipeIngredient { RecipeId = 7, IngredientId = 16, RequiredQuantity = 50, Unit = "g" },
                new RecipeIngredient { RecipeId = 7, IngredientId = 6, RequiredQuantity = 5, Unit = "g" },

                // Pileća supa
                new RecipeIngredient { RecipeId = 8, IngredientId = 18, RequiredQuantity = 500, Unit = "g" },
                new RecipeIngredient { RecipeId = 8, IngredientId = 11, RequiredQuantity = 1, Unit = "kom" },
                new RecipeIngredient { RecipeId = 8, IngredientId = 9, RequiredQuantity = 1, Unit = "kom" },
                new RecipeIngredient { RecipeId = 8, IngredientId = 6, RequiredQuantity = 5, Unit = "g" },

                // Jabukova pita
                new RecipeIngredient { RecipeId = 9, IngredientId = 19, RequiredQuantity = 4, Unit = "kom" },
                new RecipeIngredient { RecipeId = 9, IngredientId = 3, RequiredQuantity = 300, Unit = "g" },
                new RecipeIngredient { RecipeId = 9, IngredientId = 2, RequiredQuantity = 2, Unit = "kom" },
                new RecipeIngredient { RecipeId = 9, IngredientId = 5, RequiredQuantity = 100, Unit = "g" },
                new RecipeIngredient { RecipeId = 9, IngredientId = 4, RequiredQuantity = 150, Unit = "g" },

                // Limunade
                new RecipeIngredient { RecipeId = 10, IngredientId = 20, RequiredQuantity = 2, Unit = "kom" },
                new RecipeIngredient { RecipeId = 10, IngredientId = 4, RequiredQuantity = 50, Unit = "g" }
            );
        }
    }
}