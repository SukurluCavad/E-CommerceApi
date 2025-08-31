using E_commerceApi.DAL;
using E_commerceApi.DTO.OrderDto;
using E_commerceApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace E_commerceApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly AppDbContext _context;

        public OrderController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]

        public async Task<IActionResult> GetOrders()
        {
            var orders = await _context.Orders
                .Select(o => new ResultOrderDto
                {
                    Id = o.Id,
                    UserId = o.UserId,
                    Status = o.Status.ToString(),
                    OrderDate = o.OrderDate.ToString("dd-MM-yyyy"),
                    Items = o.Items.Select(p => new ResultOrderItemDto
                    {
                        ProductId = p.ProductId,
                        Quantity = p.Quantity,
                        PriceAtPurchase = p.PriceAtPurchase,

                    }).ToList()


                }).ToListAsync();
            return Ok(orders);
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> GetOrder(int id)
        {
            var order = await _context.Orders
                .Include(p => p.Items).FirstOrDefaultAsync(p => p.Id == id);

            if (order is null)
                return NotFound($"{id}idli order yoxdur");

            var result = new ResultOrderDto
            {
                Id = order.Id,
                UserId = order.UserId,
                Status = order.Status.ToString(),
                OrderDate = order.OrderDate.ToString("dd-MM-yyyy"),
                Items = order.Items.Select(p=>new ResultOrderItemDto
                {
                    ProductId = p.ProductId,
                    Quantity = p.Quantity,
                    PriceAtPurchase = p.PriceAtPurchase,

                }).ToList()

            };

            return Ok(result);
        }

        [HttpPost]

        public async Task<IActionResult> CreateOrder(CreateOrderDto dto)
        {
            var order = new Order
            {
                UserId = dto.UserId,
                Status = dto.Status,
                Items = dto.Items.Select(p => new OrderItem
                {
                    ProductId= p.ProductId,
                    Quantity = p.Quantity,
                    PriceAtPurchase = p.PriceAtPurchase,

                }).ToList()

            };

            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();
            var result = new ResultOrderDto
            {
                Id=order.Id,
                UserId = order.UserId,
                Status = order.Status.ToString(),
                OrderDate=order.OrderDate.ToString("dd-MM-yyyy"),
                Items=order.Items.Select(p=>new ResultOrderItemDto
                {
                   ProductId=p.ProductId,
                   Quantity = p.Quantity,
                   PriceAtPurchase = p.PriceAtPurchase,

                }).ToList()

            };



            return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, result);
        }

        [HttpPut("{id}")]

        public async Task<IActionResult> UpdateOrder(int id,UpdateOrderDto dto)
        {
            if (id != dto.Id)
                return BadRequest();

            var order=await _context.Orders.FindAsync(id);
            if (order is null)
                return NotFound($"{id} idli order yoxdur");

            
        
            order.Status=dto.Status;
            

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]

        public async Task<IActionResult> DeleteOrder(int id)
        {
            var order = await _context.Orders.FindAsync(id);

            if (order is null)
                return NotFound($"{id} idli order yoxdur");

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
