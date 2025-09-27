namespace Ecomm.Models.Dtos
{
    public class Cartdo
    {
        public List<CartItemdto> CartItems { get; set; } = new();
        public decimal SubTotal { get; set; }
        public decimal ShippingFee { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
