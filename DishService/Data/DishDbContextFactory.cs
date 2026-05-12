using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace DishService.Data
{
    public class DishDbContextFactory : IDesignTimeDbContextFactory<DishDbContext>
    {
        public DishDbContext CreateDbContext(string[] args)
        {
            var basePath = Directory.GetCurrentDirectory();
            var builder = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json", optional: true)
                .AddEnvironmentVariables();

            var config = builder.Build();
            var connectionString = config.GetConnectionString("DishDatabase")
                                   ?? "Server=(localdb)\\mssqllocaldb;Database=DishServiceDb;Trusted_Connection=True;";

            var optionsBuilder = new DbContextOptionsBuilder<DishDbContext>();
            optionsBuilder.UseSqlServer(connectionString);

            return new DishDbContext(optionsBuilder.Options);
        }
    }
}
