using DishService.Clients;
using DishService.DTOs;
using DishService.Models;
using DishService.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace DishService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DishesController : ControllerBase
    {
        private readonly IDishRepository _repo;
        private readonly IngredientClient _ingredientClient;
        private readonly ILogger<DishesController> _logger;

        public DishesController(IDishRepository repo, IngredientClient ingredientClient, ILogger<DishesController> logger)
        {
            _repo = repo;
            _ingredientClient = ingredientClient;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DishDto>>> GetAll()
        {
            var items = await _repo.GetAllAsync();
            var dtos = items.Select(d => new DishDto
            {
                Id = d.Id,
                Name = d.Name,
                Description = d.Description,
                Price = d.Price,
                CookingTimeMinutes = d.CookingTimeMinutes,
                Category = d.Category,
                Calories = d.Calories,
                IngredientIds = d.DishIngredients.Select(di => di.IngredientId).ToList()
            });
            return Ok(dtos);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<DishDto>> Get(int id)
        {
            var d = await _repo.GetByIdAsync(id);
            if (d == null) return NotFound();
            var dto = new DishDto
            {
                Id = d.Id,
                Name = d.Name,
                Description = d.Description,
                Price = d.Price,
                CookingTimeMinutes = d.CookingTimeMinutes,
                Category = d.Category,
                Calories = d.Calories,
                IngredientIds = d.DishIngredients.Select(di => di.IngredientId).ToList()
            };
            return Ok(dto);
        }

        [HttpPost]
        public async Task<ActionResult<DishDto>> Create([FromBody] CreateDishDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // Перевірка ingredientIds через IngredientService
            var missing = await _ingredientClient.GetMissingIdsAsync(dto.IngredientIds);
            if (missing.Any())
            {
                return BadRequest(new { message = "Some ingredientIds are missing", missingIds = missing });
            }

            var dish = new Dish
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                CookingTimeMinutes = dto.CookingTimeMinutes,
                Category = dto.Category,
                Calories = dto.Calories,
                DishIngredients = dto.IngredientIds.Select(id => new DishIngredient { IngredientId = id }).ToList()
            };

            await _repo.AddAsync(dish);

            var created = new DishDto
            {
                Id = dish.Id,
                Name = dish.Name,
                Description = dish.Description,
                Price = dish.Price,
                CookingTimeMinutes = dish.CookingTimeMinutes,
                Category = dish.Category,
                Calories = dish.Calories,
                IngredientIds = dish.DishIngredients.Select(di => di.IngredientId).ToList()
            };

            return CreatedAtAction(nameof(Get), new { id = dish.Id }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateDishDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();

            var missing = await _ingredientClient.GetMissingIdsAsync(dto.IngredientIds);
            if (missing.Any())
            {
                return BadRequest(new { message = "Some ingredientIds are missing", missingIds = missing });
            }

            existing.Name = dto.Name;
            existing.Description = dto.Description;
            existing.Price = dto.Price;
            existing.CookingTimeMinutes = dto.CookingTimeMinutes;
            existing.Category = dto.Category;
            existing.Calories = dto.Calories;

            // Оновлюємо зв'язки: видаляємо старі, додаємо нові
            existing.DishIngredients.Clear();
            foreach (var ingId in dto.IngredientIds.Distinct())
            {
                existing.DishIngredients.Add(new DishIngredient { DishId = id, IngredientId = ingId });
            }

            await _repo.UpdateAsync(existing);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();

            await _repo.DeleteAsync(id);
            return NoContent();
        }
    }
}
