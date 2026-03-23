namespace AZ204_MVC.Models
{
    public class CustomerOrder
    {
        public int OrderId { get; set; } 
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;
        public string CourseName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime OrderDateUtc { get; set; }
    }
}
