using System.ComponentModel.DataAnnotations;

namespace ProductMicroService.DAL.Entities
{
    public class Product
    {
        [Key]
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = default!;
        public string Category { get; set; } = default!;
        public int QuantityInStock { get; set; }
        public double UnitPrice { get; set; }

    }
}
