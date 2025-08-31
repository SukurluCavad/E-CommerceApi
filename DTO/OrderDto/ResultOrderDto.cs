using E_commerceApi.Models;

namespace E_commerceApi.DTO.OrderDto
{
    public class ResultOrderDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Status { get; set; } = " ";

        public string OrderDate { get; set; } = " ";

        public List<ResultOrderItemDto> Items { get; set; } = new List<ResultOrderItemDto>();
    }
}
