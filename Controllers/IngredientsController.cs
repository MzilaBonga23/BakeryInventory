using BakeryInventory.Data;
using BakeryInventory.DTOs;
using BakeryInventory.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BakeryInventory.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class IngredientsController : ControllerBase
    {
        private readonly BakeryDbContext _context;

        public IngredientsController(BakeryDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var ingredients = await _context.Ingredients.ToListAsync();
            return Ok(ingredients);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var ingredient = await _context.Ingredients.FindAsync(id);
            if (ingredient == null) 
                return NotFound();
            return Ok(ingredient);
        }

        [HttpPost]
        public async Task<IActionResult> AddIngredient(IngredientDto ingredientDto)
        {
            var ingredient = new Ingredient
            {
                Name = ingredientDto.Name,
                QuantityInStock = ingredientDto.QuantityInStock,
                ReorderLevel = ingredientDto.ReorderLevel
            };
            _context.Ingredients.Add(ingredient);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = ingredient.Id }, ingredient);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, IngredientDto ingredientDto)
        {
            var ingredient = await _context.Ingredients.FindAsync(id);
            if (ingredient == null) return NotFound();
            ingredient.Name = ingredientDto.Name;
            ingredient.ReorderLevel = ingredientDto.ReorderLevel;
            ingredient.QuantityInStock = ingredientDto.QuantityInStock;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ingredient = await _context.Ingredients.FindAsync(id);
            if(ingredient == null) return NotFound();

            _context.Ingredients.Remove(ingredient);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
