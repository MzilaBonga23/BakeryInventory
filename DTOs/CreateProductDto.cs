using BakeryInventory.Entities;

namespace BakeryInventory.DTOs
{
    public class CreateProductDto
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal Price { get; set; }

        // Use DTO, not EF entity
        public ICollection<ProductIngredientDto> Ingredients { get; set; } = new List<ProductIngredientDto>();
    }

}
