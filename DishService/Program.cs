using DishService.Clients;
using DishService.Data;
using DishService.Repositories;
using DishService.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "DishService API", Version = "v1" });
});

// DbContext
var connectionString = builder.Configuration.GetConnectionString("DishDatabase");
builder.Services.AddDbContext<DishDbContext>(options =>
    options.UseSqlServer(connectionString));

// Repositories
builder.Services.AddScoped<IDishRepository, DishRepository>();

// HttpClient for IngredientService
var ingredientBase = builder.Configuration.GetValue<string>("IngredientService:BaseUrl")?.TrimEnd('/') ?? "https://localhost:7254";
builder.Services.AddHttpClient<IngredientClient>(client =>
{
    client.BaseAddress = new Uri(ingredientBase);
    client.Timeout = TimeSpan.FromSeconds(10);
});

var app = builder.Build();

// Seed (migrations + seed)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<DishDbContext>();
    await SeedData.EnsureSeedDataAsync(db);
}

// Configure pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "DishService API v1"));
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
