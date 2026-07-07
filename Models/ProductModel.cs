namespace first_mvc_web_app.Models
{
    public class ProductModel
    {
        public int Id { get; set; }
        public string ProductName { get; set; } = null!;
        public string ProductDescription { get; set; } = null!;
        public decimal ProductPrice { get; set; } = 0.00m;
        public string ProductColor { get; set; } = null!;
    }
}
