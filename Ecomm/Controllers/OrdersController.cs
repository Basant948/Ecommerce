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
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly ApplicationDbContext context;

        public OrdersController(ApplicationDbContext context)
        {
            this.context = context;
        }
        [Authorize]
        [HttpGet]
        public IActionResult GerOrders(int? page)
        {
            int userid = JwtReader.GetUsersId(User);
            string role = context.Users.Find(userid).Role ?? ""; // jwtreader.getuserrole(user)

            IQueryable<Order> query = context.Orders.Include(o => o.User)
                .Include(o => o.OrderItems).ThenInclude(oi => oi.Product);

            if(role!= "admin")
            {
                query = query.Where(o => o.UserId == userid); ;
            }
            query = query.OrderByDescending(o => o.Id);

            //implement pagination
            if(page == null || page<1)
            {
                page = 1;
            }
            int pageSize = 5;
            int totalPages = 0;

            decimal count = query.Count();
            totalPages = (int)Math.Ceiling(count / pageSize);

            query = query.Skip((int)(page - 1) * pageSize).Take(pageSize);


            //read orders
            var orders = query.ToList();

            foreach(var order in orders)
            {
                //get rid of object cycle
                foreach(var item in order.OrderItems)
                {
                    item.Order = null;
                }
                order.User.Password = "";
            }
            var response = new
            {
                Orders =orders,
                TotalPages = totalPages,
                PageSize = pageSize,
                Page = page
            };
            return Ok(response);          
        }
        [Authorize]
        [HttpGet("{id}")]
        public IActionResult GetOrders (int id)
        {
            int userId = JwtReader.GetUsersId(User);
            string role = context.Users.Find(userId)?.Role ?? "";

            Order? order = null;
            if (role =="admin")
            {
                order = context.Orders.Include(o => o.User)
                    .Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
                    .FirstOrDefault(o => o.Id == id);
            }
            else
            {
                order = context.Orders.Include(o => o.User)
                    .Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
                    .FirstOrDefault(o => o.Id == id && o.UserId == userId);
            }
            if (order ==null)
            {
                return NotFound();
            }
            foreach (var item in order.OrderItems)
            {
                item.Order = null;
            }
            order.User.Password = "";

            return Ok(order);
        }
        [Authorize(Roles = "admin")]
        [HttpPost("{id}")]
        public IActionResult UpdateOrder(int id, [FromBody] OrderUpdateModel model)
        {
            // Check if at least one status is provided
            if (model.PaymentStatus == null && model.OrderStatus == null)
            {
                ModelState.AddModelError("UpdateOrder", "Nothing to update - please provide either paymentStatus or orderStatus");
                return BadRequest(ModelState);
            }

            // Validate payment status if provided
            if (model.PaymentStatus != null && !OrderHelper.PaymentStatuses.Contains(model.PaymentStatus))
            {
                ModelState.AddModelError("PaymentStatus", $"Invalid payment status. Valid values are: {string.Join(", ", OrderHelper.PaymentStatuses)}");
                return BadRequest(ModelState);
            }

            // Validate order status if provided
            if (model.OrderStatus != null && !OrderHelper.OrderStatuses.Contains(model.OrderStatus))
            {
                ModelState.AddModelError("OrderStatus", $"Invalid order status. Valid values are: {string.Join(", ", OrderHelper.OrderStatuses)}");
                return BadRequest(ModelState);
            }

            var order = context.Orders.Find(id);
            if (order == null)
            {
                return NotFound();
            }

            // Update only the fields that were provided
            if (model.PaymentStatus != null)
            {
                order.PaymentStatus = model.PaymentStatus;
            }

            if (model.OrderStatus != null)
            {
                order.OrderStatus = model.OrderStatus;
            }

            context.SaveChanges();

            return Ok(order);
        }

        [Authorize]
        [HttpPost]
        public IActionResult CreateOrder(Orderdto orderdto)
        {
            if (!OrderHelper.PaymentMethods.ContainsKey(orderdto.PaymentMethod))
            {
                ModelState.AddModelError("Payment method", "Please select valid payment method");
                return BadRequest(ModelState);
            }
            int userId = JwtReader.GetUsersId(User);
            var user = context.Users.Find(userId);
            if (user == null)
            {
                ModelState.AddModelError("Order", "Unable to create order");
                return BadRequest(ModelState);
            }
            var productDictionary = OrderHelper.GetProductDictionary(orderdto.ProductIdentifiers);
            // create a new order
            Order order = new Order();
            order.UserId = userId;
            order.CreatedAt = DateTime.Now;
            order.ShippingFee = OrderHelper.ShippingFee;
            order.DeliveryAddress = orderdto.DeliveryAddress;
            order.PaymentStatus = OrderHelper.PaymentStatuses[0];//pending
            order.OrderStatus = OrderHelper.OrderStatuses[0];//created

            foreach (var pair in productDictionary)
            {
                int productId = pair.Key;
                var product = context.Products.Find(productId);
                if (product == null)
                {
                    ModelState.AddModelError("Product", "Product with id" + productId + "is not available ");
                    return BadRequest(ModelState);
                }
                var orderItem = new OrderItems();
                orderItem.ProductId = productId;
                orderItem.Quantity = pair.Value;
                orderItem.UnitPrice = product.Price;

                order.OrderItems.Add(orderItem);
            }
            if (order.OrderItems.Count < 1)
            {
                ModelState.AddModelError("Order", "Unable to create order ");
                return BadRequest(ModelState);
            }
            //save
            context.Orders.Add(order);
            context.SaveChanges();

            // get rig of the object cycle
            foreach(var item in order.OrderItems)
            {
                item.Order = null;
            }
            //hide user pswrd
            order.User.Password = "";
            return Ok(order);
        }
        [Authorize(Roles = "admin")]
        [HttpDelete("{id}")]
        public IActionResult DeleteOrder(int id)
        {
            var order = context.Orders.Find(id);
            if(order ==null)
            {
                return NotFound();
            }
            context.Orders.Remove(order);
            context.SaveChanges();

            return Ok();
        }

    }
}