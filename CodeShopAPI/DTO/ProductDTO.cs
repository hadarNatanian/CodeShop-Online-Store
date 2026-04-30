namespace DTO
{
    public class ProductDTO
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public String CategoryName { get; set; }
        public String CompanyName { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string? Image { get; set; }
        public DateOnly? LastUpdateDate { get; set; }

    }
}
