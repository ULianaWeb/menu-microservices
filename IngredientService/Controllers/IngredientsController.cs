using IngredientService.DTOs;
using IngredientService.Models;
using IngredientService.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace IngredientService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IngredientsController : ControllerBase
    {
        private readonly IIngredientRepository _repo;
        private readonly ILogger<IngredientsController> _logger;

        public IngredientsController(IIngredientRepository repo, ILogger<IngredientsController> logger)
        {
            _repo = repo;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<IngredientDto>>> GetAll()
        {
            var items = await _repo.GetAllAsync();
            var dtos = items.Select(i => new IngredientDto
            {
                Id = i.Id,
                Name = i.Name,
                Unit = i.Unit,
                Calories = i.Calories
            });
            return Ok(dtos);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<IngredientDto>> Get(int id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(new IngredientDto
            {
                Id = item.Id,
                Name = item.Name,
                Unit = item.Unit,
                Calories = item.Calories
            });
        }

        [HttpPost]
        public async Task<ActionResult<IngredientDto>> Create([FromBody] IngredientCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var ing = new Ingredient
            {
                Name = dto.Name,
                Unit = dto.Unit,
                Calories = dto.Calories
            };

            await _repo.AddAsync(ing);

            var created = new IngredientDto
            {
                Id = ing.Id,
                Name = ing.Name,
                Unit = ing.Unit,
                Calories = ing.Calories
            };

            return CreatedAtAction(nameof(Get), new { id = ing.Id }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] IngredientCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var ing = await _repo.GetByIdAsync(id);
            if (ing == null) return NotFound();

            ing.Name = dto.Name;
            ing.Unit = dto.Unit;
            ing.Calories = dto.Calories;

            await _repo.UpdateAsync(ing);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ing = await _repo.GetByIdAsync(id);
            if (ing == null) return NotFound();

            await _repo.DeleteAsync(id);
            return NoContent();
        }

        // Endpoint для валідації набору id: повертає масив відсутніх id (порожній — всі існують)
        // GET /api/ingredients/exists?ids=1,2,3
        [HttpGet("exists")]
        public async Task<ActionResult<IEnumerable<int>>> CheckExists([FromQuery] string ids)
        {
            if (string.IsNullOrWhiteSpace(ids)) return BadRequest("ids query parameter is required, e.g. ?ids=1,2,3");

            var parsed = ids.Split(',', StringSplitOptions.RemoveEmptyEntries)
                            .Select(s => {
                                bool ok = int.TryParse(s.Trim(), out var v);
                                return (ok, v);
                            }).ToList();

            if (parsed.Any(p => !p.ok)) return BadRequest("ids must be integers separated by commas.");

            var idList = parsed.Select(p => p.v).ToList();
            var missing = await _repo.GetMissingIdsAsync(idList);
            return Ok(missing); // [] if none missing
        }
    }
}
