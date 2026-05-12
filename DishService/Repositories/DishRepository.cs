using DishService.Data;
using DishService.Models;
using Microsoft.EntityFrameworkCore;

namespace DishService.Repositories
{
    public class DishRepository : IDishRepository
    {
        private readonly DishDbContext _db;

        public DishRepository(DishDbContext db)
        {
            _db = db;
        }

        public async Task AddAsync(Dish dish)
        {
            _db.Dishes.Add(dish);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _db.Dishes.FindAsync(id);
            if (entity == null) return;
            _db.Dishes.Remove(entity);
            await _db.SaveChangesAsync();
        }

        public async Task<IEnumerable<Dish>> GetAllAsync()
        {
            return await _db.Dishes
                .Include(d => d.DishIngredients)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Dish?> GetByIdAsync(int id)
        {
            return await _db.Dishes
                .Include(d => d.DishIngredients)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task UpdateAsync(Dish dish)
        {
            _db.Dishes.Update(dish);
            await _db.SaveChangesAsync();
        }
    }
}
