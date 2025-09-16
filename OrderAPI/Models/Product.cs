using System.ComponentModel.DataAnnotations.Schema;

namespace OrderAPI.Models
{
    [Table("product")]
    public class Product
    {
        public Guid ProductID { get; set; }
        public int Quantity { get; set; }
    }
}
