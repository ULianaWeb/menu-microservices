using System.ComponentModel.DataAnnotations;

namespace DishService.Models
{
    public class Dish
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public int CookingTimeMinutes { get; set; }

        public string? Category { get; set; }

        public int Calories { get; set; }

        public ICollection<DishIngredient> DishIngredients { get; set; } = new List<DishIngredient>();
    }
}
