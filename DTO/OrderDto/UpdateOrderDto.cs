using E_commerceApi.Models;

namespace E_commerceApi.DTO.OrderDto
{
    public class UpdateOrderDto
    {
        public int Id { get; set; }
        
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        

    }
}
