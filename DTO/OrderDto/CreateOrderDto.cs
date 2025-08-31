using E_commerceApi.Models;

namespace E_commerceApi.DTO.OrderDto
{
    public class CreateOrderDto
    {
        public int UserId { get; set; }
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public List<CreateOrderItemDto> Items { get; set; } = new List<CreateOrderItemDto>();
    }
}
