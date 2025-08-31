using E_commerceApi.DAL;
using E_commerceApi.DTO;
using E_commerceApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Writers;
using System.Security.Principal;

namespace E_commerceApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductController(AppDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            var products = await _context.Products
                .Select(p=>new ResultProductDto
                {
                    Id=p.Id,
                    Name=p.Name,
                    Description=p.Description,
                    Price=p.Price,
                    StockQuantity=p.StockQuantity,

                }).ToListAsync();

            return Ok(products);
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> GetProduct(int id)
        {
            var product = await _context.Products
                .Include(p => p.CartItems).Include(p => p.OrderItems).FirstOrDefaultAsync(p => p.Id == id);

            if (product is null)
                return NotFound($"{id} idli product yoxdur");

            var result = new ResultProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
               
            };

            return Ok(result);
        }

        [HttpPost]

        public async Task<IActionResult> CreateProduct(CreateProductDto dto)
        {
            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                StockQuantity= dto.StockQuantity,
                
            };

            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
            var result = new ResultProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
            };
            return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, result);
        }

        [HttpPut("{id}")]

        public async Task<IActionResult> UpdateProduct(int id,UpdateProductDto dto)
        {
            if (id != dto.Id)
                return BadRequest();

            var product = await _context.Products.FindAsync(id);

            if (product is null)
                return NotFound($"{id}idli product yoxdur");

            
            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Price = dto.Price;
            product.StockQuantity = dto.StockQuantity;
           

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]

        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product is null)
                return NotFound($"{id} idli product yoxdur");

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
