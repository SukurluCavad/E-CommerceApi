namespace E_commerceApi.DTO.OrderDto
{
    public class ResultOrderItemDto
    {
        public int ProductId { get; set; }

        public int Quantity { get; set; }
        public decimal PriceAtPurchase { get; set; }
    }
}
