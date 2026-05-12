using System.ComponentModel.DataAnnotations;

namespace IngredientService.DTOs
{
    public class IngredientCreateDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Unit { get; set; } = string.Empty;

        [Range(0, 100000)]
        public int Calories { get; set; }
    }
}
