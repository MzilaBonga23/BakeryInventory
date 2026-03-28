using BakeryInventory.Data;
using BakeryInventory.DTOs;
using BakeryInventory.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BakeryInventory.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly BakeryDbContext productContext;

        public ProductsController(BakeryDbContext productContext)
        {
            this.productContext = productContext;
        }

        [HttpGet]
        public async Task<IActionResult> getAll()
        {
            var products = await productContext.Products
                        .Include(p => p.ProductIngredients)
                            .ThenInclude(pi => pi.Ingredient)
                        .Select(p => new
                        {
                            p.Id,
                            p.Name,
                            p.Price,
                            Ingredients = p.ProductIngredients.Select(i => new
                            {
                                i.IngredientId,
                                IngredientName = i.Ingredient.Name,
                                i.QuantityRequired
                            })
                        })
                        .ToListAsync();

            return Ok(products);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product =  await productContext.Products
                .Include(p=> p.ProductIngredients)
                .ThenInclude(pi=> pi.Ingredient)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(CreateProductDto prodDto)
        {
            var product = new Product
            {
                Name = prodDto.Name,
                Price = prodDto.Price
            };

            foreach (var ingredient in prodDto.Ingredients)
            {
                product.ProductIngredients.Add(new ProductIngredient
                {
                    IngredientId = ingredient.IngredientId,
                    QuantityRequired = ingredient.QuantityRequired
                });
            }

            productContext.Products.Add(product);
            await productContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new {id = product.Id},product);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, CreateProductDto prodDto)
        {
            var product =  await productContext.Products.Include(p=> p.ProductIngredients).FirstOrDefaultAsync(p => p.Id == id);
            if (product == null)
                return NotFound();

            product.Name = prodDto.Name;
            product.Price = prodDto.Price;

            product.ProductIngredients.Clear();

            foreach (var ingredient in prodDto.Ingredients)
            {
                product.ProductIngredients.Add(new ProductIngredient
                {
                    IngredientId = ingredient.IngredientId,
                    QuantityRequired = ingredient.QuantityRequired
                });
            }
            await productContext.SaveChangesAsync();
            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await productContext.Products.FindAsync(id);

            if (product == null)
                return NotFound();

            productContext.Products.Remove(product);
            await productContext.SaveChangesAsync();

            return NoContent();
        }

    }
}
