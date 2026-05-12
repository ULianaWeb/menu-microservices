namespace DishService.DTOs
{
    public class DishDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int CookingTimeMinutes { get; set; }
        public string? Category { get; set; }
        public int Calories { get; set; }
        public List<int> IngredientIds { get; set; } = new List<int>();
    }
}
