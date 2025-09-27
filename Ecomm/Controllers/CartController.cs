using Ecomm.Data;
using Ecomm.Data.Services;
using Ecomm.Models;
using Ecomm.Models.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ecomm.Controllers
{

    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ApplicationDbContext context;

        public CartController(ApplicationDbContext context)
        {
            this.context = context;
        }
        [HttpGet("PaymentMethods")]
        public IActionResult GetPaymentMethods()
        {
            return Ok(OrderHelper.PaymentMethods);
        }
        [HttpGet]
        public IActionResult GetCart()
        {
            var userId = User.FindFirst("id")?.Value;
            if (userId == null)
                return Unauthorized();

            var cart = context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                .FirstOrDefault(c => c.UserId == userId);

            if (cart == null || !cart.CartItems.Any())
            {
                return Ok(new Cartdo()); // Empty cart
            }

            Cartdo cartdo = new Cartdo();
            cartdo.CartItems = cart.CartItems.Select(ci => new CartItemdto
            {
                Product = ci.Product,
                Quantity = ci.Quantity
            }).ToList();

            cartdo.SubTotal = cartdo.CartItems.Sum(ci => ci.Product.Price * ci.Quantity);
            cartdo.ShippingFee = OrderHelper.ShippingFee;
            cartdo.TotalPrice = cartdo.SubTotal + cartdo.ShippingFee;

            return Ok(cartdo);
        }
        [HttpPost("AddItem")]
        public IActionResult AddItem([FromBody] AddCartItemDto model)
        {
            var userId = User.FindFirst("id")?.Value;
            if (userId == null)
                return Unauthorized();

            // Check if product exists
            var product = context.Products.Find(model.ProductId);
            if (product == null)
                return NotFound("Product not found");

            // Get or create cart for user
            var cart = context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefault(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new Cart { UserId = userId };
                context.Carts.Add(cart);
                context.SaveChanges();
            }

            // Check if product already in cart
            var cartItem = cart.CartItems.FirstOrDefault(ci => ci.ProductId == model.ProductId);

            if (cartItem != null)
            {
                // Update quantity if product already in cart
                cartItem.Quantity += model.Quantity;
            }
            else
            {
                // Add new item to cart
                cart.CartItems.Add(new CartItem
                {
                    ProductId = model.ProductId,
                    Quantity = model.Quantity
                });
            }

            context.SaveChanges();

            // Return updated cart
            return GetCart();
        }
        [HttpDelete("{productId}")]
        public IActionResult RemoveItem(int productId)
        {
            var userId = User.FindFirst("id")?.Value;
            if (userId == null)
                return Unauthorized();

            var cart = context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefault(c => c.UserId == userId);

            if (cart == null)
                return NotFound("Cart not found");

            var cartItem = cart.CartItems.FirstOrDefault(ci => ci.ProductId == productId);
            if (cartItem == null)
                return NotFound("Item not found in cart");

            context.CartItems.Remove(cartItem);
            context.SaveChanges();

            return Ok(new { message = "Item removed from cart" });
        }
    }
}
