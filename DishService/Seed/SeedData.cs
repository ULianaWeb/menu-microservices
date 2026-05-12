using DishService.Data;
using DishService.Models;
using Microsoft.EntityFrameworkCore;

namespace DishService.Seed
{
    public static class SeedData
    {
        public static async Task EnsureSeedDataAsync(DishDbContext db)
        {
            await db.Database.MigrateAsync();

            if (!await db.Dishes.AnyAsync())
            {
                // Приклад: створюємо порожні страви без інгредієнтів (або з id, які існують у IngredientService)
                db.Dishes.AddRange(
                    new Dish { Name = "Greek salad", Description = "Greek salad", Price = 100m, CookingTimeMinutes = 10, Category = "Salad", Calories = 200 },
                    new Dish { Name = "Tomato soup", Description = "Italian tomato soup", Price = 200m, CookingTimeMinutes = 20, Category = "Soup", Calories = 400 }
                );
                await db.SaveChangesAsync();
            }
        }
    }
}
