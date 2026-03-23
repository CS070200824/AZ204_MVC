using System.ComponentModel.DataAnnotations;

namespace AZ204_MVC.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public string Customer { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Course { get; set; } = string.Empty;
        public decimal Amount { get; set; } = 0;

        [Display(Name = "Order date UTC")]
        public DateTime OrderDateUTC { get; set; } = DateTime.UtcNow;
        public string Notes { get; set; } = string.Empty;
    }
}
