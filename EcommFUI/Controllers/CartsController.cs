using Microsoft.AspNetCore.Mvc;

namespace EcommFUI.Controllers
{
    public class CartsController : Controller
    {
        public IActionResult Cart()
        {
            return View();
        }
    }
}
