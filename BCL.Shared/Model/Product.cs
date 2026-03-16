namespace BCL.Shared.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal Cost { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public bool IsSeasonal { get; set; }
        public DateTime IntroducedDate { get; set; }
    }
}
