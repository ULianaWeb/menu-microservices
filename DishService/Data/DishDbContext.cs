using DishService.Models;
using Microsoft.EntityFrameworkCore;

namespace DishService.Data
{
    public class DishDbContext : DbContext
    {
        public DishDbContext(DbContextOptions<DishDbContext> options) : base(options) { }

        public DbSet<Dish> Dishes { get; set; } = null!;

        public DbSet<DishIngredient> DishIngredients { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Dish>(b =>
            {
                b.HasKey(d => d.Id);
                b.Property(d => d.Name).IsRequired().HasMaxLength(200);
                b.Property(d => d.Price).HasPrecision(18, 2);
            });

            modelBuilder.Entity<DishIngredient>(b =>
            {
                b.HasKey(di => new { di.DishId, di.IngredientId });
                b.HasOne(di => di.Dish)
                 .WithMany(d => d.DishIngredients)
                 .HasForeignKey(di => di.DishId)
                 .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
