using Microsoft.AspNetCore.Mvc;

namespace EcommFUI.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Prod()
        {
            return View();
        }
    }
}
