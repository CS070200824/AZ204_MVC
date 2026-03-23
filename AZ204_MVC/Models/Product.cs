namespace AZ204_MVC.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal CostPrice { get; set; }
        public decimal CustomerPrice { get; set; }
        public string SKU { get; set; } = string.Empty;
        public int StockQty { get; set; }
        public bool IsActive { get; set; }
    }
}
