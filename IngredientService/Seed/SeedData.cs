using IngredientService.Data;
using IngredientService.Models;
using Microsoft.EntityFrameworkCore;

namespace IngredientService.Seed
{
    public static class SeedData
    {
        public static async Task EnsureSeedDataAsync(IngredientDbContext db)
        {
            await db.Database.MigrateAsync();

            if (!await db.Ingredients.AnyAsync())
            {
                db.Ingredients.AddRange(
                    new Ingredient { Name = "Помідор", Unit = "шт", Calories = 20 },
                    new Ingredient { Name = "Сир моцарела", Unit = "г", Calories = 280 },
                    new Ingredient { Name = "Базилік", Unit = "г", Calories = 23 }
                );
                await db.SaveChangesAsync();
            }
        }
    }
}
