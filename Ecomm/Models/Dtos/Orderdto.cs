using System.ComponentModel.DataAnnotations;

namespace Ecomm.Models.Dtos
{
    public class Orderdto
    {
        [Required]
        public string ProductIdentifiers { get; set; } = "";
        [Required]
        public string DeliveryAddress { get; set; } = "";
        [Required]
        public string PaymentMethod { get; set; } = "";
    }
}
