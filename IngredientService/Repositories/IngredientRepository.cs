using IngredientService.Data;
using IngredientService.Models;
using Microsoft.EntityFrameworkCore;

namespace IngredientService.Repositories
{
    public class IngredientRepository : IIngredientRepository
    {
        private readonly IngredientDbContext _db;

        public IngredientRepository(IngredientDbContext db)
        {
            _db = db;
        }

        public async Task AddAsync(Ingredient ingredient)
        {
            _db.Ingredients.Add(ingredient);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _db.Ingredients.FindAsync(id);
            if (entity == null) return;
            _db.Ingredients.Remove(entity);
            await _db.SaveChangesAsync();
        }

        public async Task<IEnumerable<Ingredient>> GetAllAsync()
        {
            return await _db.Ingredients.AsNoTracking().ToListAsync();
        }

        public async Task<Ingredient?> GetByIdAsync(int id)
        {
            return await _db.Ingredients.AsNoTracking().FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task UpdateAsync(Ingredient ingredient)
        {
            _db.Ingredients.Update(ingredient);
            await _db.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _db.Ingredients.AnyAsync(i => i.Id == id);
        }

        public async Task<IEnumerable<int>> GetMissingIdsAsync(IEnumerable<int> ids)
        {
            var existing = await _db.Ingredients
                .Where(i => ids.Contains(i.Id))
                .Select(i => i.Id)
                .ToListAsync();

            return ids.Except(existing).ToList();
        }
    }
}
