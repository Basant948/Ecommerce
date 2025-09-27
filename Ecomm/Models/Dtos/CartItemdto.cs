namespace Ecomm.Models.Dtos
{
    public class CartItemdto
    {
        public Product Product { get; set; } = new Product();
        public int Quantity { get; set; }
    }
}
