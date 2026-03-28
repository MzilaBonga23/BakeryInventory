namespace BakeryInventory.DTOs
{
    public class IngredientDto
    {
        public string Name { get; set; } = null!;
        public decimal QuantityInStock { get; set; }
        public decimal ReorderLevel { get; set; }
    }
}
