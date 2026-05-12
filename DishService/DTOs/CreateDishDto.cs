using System.ComponentModel.DataAnnotations;

namespace DishService.DTOs
{
    public class CreateDishDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Range(0, 100000)]
        public decimal Price { get; set; }

        [Range(0, 10000)]
        public int CookingTimeMinutes { get; set; }

        public string? Category { get; set; }

        [Range(0, 100000)]
        public int Calories { get; set; }

        [Required]
        public List<int> IngredientIds { get; set; } = new List<int>();
    }
}
