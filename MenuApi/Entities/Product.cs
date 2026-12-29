namespace MenuApi.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsFeatured { get; set; }
        public int DiscountPercentage { get; set; }
        public int HappyHourPercentage { get; set; }
        public bool HappyHourEnabled { get; set; }
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
