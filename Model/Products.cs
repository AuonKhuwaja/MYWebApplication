using System.ComponentModel.DataAnnotations;

namespace MYWebApplication.Model
{
    public class Products
    {
        [Key]
        public int ProductID { get; set; }

        public string ProductName { get; set; } = "";

        public string Description { get; set; } = "";

        public decimal Price { get; set; }

        public int? StockQuantity { get; set; }

        public DateTime? CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public bool? flgActive { get; set; }

        public bool? flgDelete { get; set; }

    }

}
