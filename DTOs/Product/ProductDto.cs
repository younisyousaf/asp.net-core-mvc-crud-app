namespace first_mvc_web_app.DTOs.Product
{
    public class ProductDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public string ProductDescription { get; set; } = null!;
        public decimal ProductPrice { get; set; } = 0.00m;
        public string ProductColor { get; set; } = null!;
    }
}
