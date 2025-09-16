using System.ComponentModel.DataAnnotations.Schema;

namespace OrderAPI.Models
{
    [Table("order")]
    public class Order
    {
        public Guid OrderID { get; set; }
        public string CustomerName { get; set; }
        public DateTime CreatedAt { get; set; }
        public virtual  List<Product> Items { get; set; }
    }
}
