using Microsoft.AspNetCore.Mvc;

namespace EcommFUI.Controllers
{
    public class CheckoutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
