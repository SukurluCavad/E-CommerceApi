using E_commerceApi.DTO.CartDto;
using System.Reflection.Metadata.Ecma335;
using System.Security.Principal;

namespace E_commerceApi.Models
{
    public class Cart
    {
        public int Id { get; set; }
        public int UserId{ get; set; }

        public List<CartItem> Items { get; set; } = new List<CartItem>();
    }
}
