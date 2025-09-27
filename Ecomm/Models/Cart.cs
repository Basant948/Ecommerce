using System.ComponentModel.DataAnnotations;

namespace Ecomm.Models
{
    public class Cart
    {
        [Key]
        public int Id { get; set; }

        public string UserId { get; set; } // FK to AspNetUsers

        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    }
}
