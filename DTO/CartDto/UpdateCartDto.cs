using E_commerceApi.Models;

namespace E_commerceApi.DTO.CartDto
{
    public class UpdateCartDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }

        public List<ResultCartItemDto> Items { get; set; } = new List<ResultCartItemDto>();
    }
}
