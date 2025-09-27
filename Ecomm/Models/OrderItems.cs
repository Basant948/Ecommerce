using Microsoft.EntityFrameworkCore;

namespace Ecomm.Models
{
    public class OrderItems
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        [Precision(16, 2)]
        public decimal UnitPrice { get; set; }
        //navigation propertie
        public Order Order { get; set; }
        public Product Product { get; set; }
    }
}
