using E_commerceApi.Models;

namespace E_commerceApi.DTO.CartDto
{
    public class CreateCartDto
    {
        public int UserId { get; set; }
        public List<ResultCartItemDto> Items { get; set; } = new List<ResultCartItemDto>();
    }
}
