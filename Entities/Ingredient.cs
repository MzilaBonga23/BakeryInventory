namespace BakeryInventory.Entities
{
    public class Ingredient
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public decimal QuantityInStock { get; set; }
        public decimal ReorderLevel { get; set; }
    }
}