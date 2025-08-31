namespace E_commerceApi.DTO
{
    public class UpdateProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public decimal Price { get; set; }

        public int StockQuantity { get; set; }
    }
}
