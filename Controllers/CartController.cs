using E_commerceApi.DAL;
using E_commerceApi.DTO.CartDto;
using E_commerceApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Runtime.InteropServices;

namespace E_commerceApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CartController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]

        public async Task<IActionResult> GetCarts()
        {
            var carts=await _context.Carts
                .Select(p=>new ResultCartDto
                {
                    Id = p.Id,
                    UserId = p.UserId,
                    Items=p.Items.Select(i=>new ResultCartItemDto
                    {
                        ProductId= i.ProductId,
                        Quantity = i.Quantity,
                    }).ToList()

                }).ToListAsync();

            return Ok(carts);
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> GetCart(int id)
        {
            var cart = await _context.Carts
                .Include(p=>p.Items).FirstOrDefaultAsync(p=>p.Id==id);

            if (cart is null)
                return NotFound($"{id} idli cart yoxdur");

            var result = new ResultCartDto
            {
                Id = cart.Id,
                UserId = cart.UserId,
                Items = cart.Items.Select(i => new ResultCartItemDto
                {
                    ProductId= i.ProductId,
                    Quantity = i.Quantity,
                }).ToList()
            };

            return Ok(result);
        }

        [HttpPost]

        public async Task<IActionResult> CreateCart(CreateCartDto dto)
        {
            var cart = new Cart
            {
                UserId = dto.UserId,
                Items = dto.Items.Select(p => new CartItem
                {
                    ProductId= p.ProductId,
                    Quantity = p.Quantity,
                }).ToList()
            };

            await _context.Carts.AddAsync(cart);
            await _context.SaveChangesAsync();

            var result = new ResultCartDto
            {
                Id= cart.Id,
                UserId= cart.UserId,
                Items=cart.Items.Select(p=>new ResultCartItemDto
                {
                    ProductId = p.ProductId,
                    Quantity = p.Quantity,
                }).ToList()
            };

            return CreatedAtAction(nameof(GetCart), new {id=cart.Id},result);


        }

        [HttpPut("{id}")]

        public async Task<IActionResult> UpdateCart(int id,UpdateCartDto dto)
        {
            if (id != dto.Id)
                return BadRequest();

            var cart = await _context.Carts.FindAsync(id);
            if (cart is null)
                return NotFound($"{id} idli cart yoxdur");

            
            cart.UserId=dto.UserId;
            cart.Items=dto.Items.Select(p=>new CartItem
            {
                ProductId= p.ProductId,
                Quantity= p.Quantity,
            }).ToList();

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]

        public async Task<IActionResult> DeleteCart(int id)
        {
            var cart = await _context.Carts.FindAsync(id);

            if (cart is null)
                return NotFound($"{id} idli cart yoxdur");

            _context.Carts.Remove(cart);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
