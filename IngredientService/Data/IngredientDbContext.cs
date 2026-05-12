using IngredientService.Models;
using Microsoft.EntityFrameworkCore;

namespace IngredientService.Data
{
    public class IngredientDbContext : DbContext
    {
        public IngredientDbContext(DbContextOptions<IngredientDbContext> options) : base(options) { }

        public DbSet<Ingredient> Ingredients { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Ingredient>(b =>
            {
                b.HasKey(i => i.Id);
                b.Property(i => i.Name).IsRequired().HasMaxLength(200);
                b.Property(i => i.Unit).IsRequired().HasMaxLength(50);
                b.Property(i => i.Calories).HasDefaultValue(0);
            });
        }
    }
}
