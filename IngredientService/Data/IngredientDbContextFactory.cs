using IngredientService.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace IngredientService.Data
{
    // Фабрика, яку EF Tools використовує у дизайн-часі для створення DbContext
    public class IngredientDbContextFactory : IDesignTimeDbContextFactory<IngredientDbContext>
    {
        public IngredientDbContext CreateDbContext(string[] args)
        {
            // Шукаємо appsettings.json у поточній директорії проекту
            var basePath = Directory.GetCurrentDirectory();
            var builder = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json", optional: true)
                .AddEnvironmentVariables();

            var config = builder.Build();
            var connectionString = config.GetConnectionString("IngredientDatabase")
                                   ?? "Server=(localdb)\\mssqllocaldb;Database=IngredientServiceDb;Trusted_Connection=True;";

            var optionsBuilder = new DbContextOptionsBuilder<IngredientDbContext>();
            optionsBuilder.UseSqlServer(connectionString);

            return new IngredientDbContext(optionsBuilder.Options);
        }
    }
}
