using Microsoft.AspNetCore.Mvc;

namespace EcommFUI.Controllers
{
    public class OrderController : Controller
    {
        public IActionResult Myorder()
        {
            return View();
        }
        public IActionResult Adminorder()
        {
            return View();
        }
        public IActionResult Checkout()
        {
            return View();
        }

        public IActionResult OrderConfirmation(int id)
        {
            ViewBag.OrderId = id;
            return View();
        }

    }
}
