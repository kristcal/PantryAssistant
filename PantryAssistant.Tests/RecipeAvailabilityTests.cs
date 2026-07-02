using System;
using System.Collections.Generic;
using System.Text;

using Moq;
using FluentAssertions;
using PantryAssistant.API.Features.Recipes;
using PantryAssistant.Domain.Entities;
using PantryAssistant.Domain.Interfaces;

namespace PantryAssistant.Tests
{
    public class RecipeAvailabilityTests
    {
        private readonly Mock<IUnitOfWork> _uowMock;

        public RecipeAvailabilityTests()
        {
            _uowMock = new Mock<IUnitOfWork>();
        }

        [Fact]
        public async Task GetAvailableRecipes_ShouldReturnRecipe_WhenAllIngredientsAvailable()
        {
            // Arrange
            var userId = "test-user-id";

            var recipes = new List<Recipe>
            {
                new Recipe
                {
                    Id = 1,
                    Name = "Palačinke",
                    Description = "Klasične palačinke",
                    Instructions = "Pomešaj i peći.",
                    Category = new RecipeCategory { Name = "Doručak" },
                    RecipeIngredients = new List<RecipeIngredient>
                    {
                        new RecipeIngredient { IngredientId = 1, RequiredQuantity = 200, Unit = "ml",
                            Ingredient = new Ingredient { Name = "Mleko" } },
                        new RecipeIngredient { IngredientId = 2, RequiredQuantity = 2, Unit = "kom",
                            Ingredient = new Ingredient { Name = "Jaje" } }
                    }
                }
            };

            _uowMock.Setup(u => u.Recipes.GetAvailableRecipesAsync(userId))
                .ReturnsAsync(recipes);

            var handler = new GetAvailableRecipesHandler(_uowMock.Object);

            // Act
            var result = await handler.Handle(new GetAvailableRecipesQuery(userId), CancellationToken.None);

            // Assert
            result.Should().HaveCount(1);
            result.First().Name.Should().Be("Palačinke");
        }

        [Fact]
        public async Task GetAvailableRecipes_ShouldReturnEmpty_WhenNoIngredientsAvailable()
        {
            // Arrange
            var userId = "test-user-id";

            _uowMock.Setup(u => u.Recipes.GetAvailableRecipesAsync(userId))
                .ReturnsAsync(new List<Recipe>());

            var handler = new GetAvailableRecipesHandler(_uowMock.Object);

            // Act
            var result = await handler.Handle(new GetAvailableRecipesQuery(userId), CancellationToken.None);

            // Assert
            result.Should().BeEmpty();
        }

        [Fact]
        public async Task GetAlmostAvailableRecipes_ShouldReturnRecipes_WhenMaxMissingIsRespected()
        {
            // Arrange
            var userId = "test-user-id";

            var recipes = new List<Recipe>
            {
                new Recipe
                {
                    Id = 2,
                    Name = "Omlet",
                    Description = "Brz omlet",
                    Instructions = "Peći na puteru.",
                    Category = new RecipeCategory { Name = "Doručak" },
                    RecipeIngredients = new List<RecipeIngredient>
                    {
                        new RecipeIngredient { IngredientId = 2, RequiredQuantity = 3, Unit = "kom",
                            Ingredient = new Ingredient { Name = "Jaje" } }
                    }
                }
            };

            _uowMock.Setup(u => u.Recipes.GetAlmostAvailableRecipesAsync(userId, 2))
                .ReturnsAsync(recipes);

            var handler = new GetAlmostAvailableRecipesHandler(_uowMock.Object);

            // Act
            var result = await handler.Handle(new GetAlmostAvailableRecipesQuery(userId, 2), CancellationToken.None);

            // Assert
            result.Should().HaveCount(1);
            result.First().Name.Should().Be("Omlet");
        }
    }
}