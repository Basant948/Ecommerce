using Microsoft.AspNetCore.Mvc;

namespace EcommFUI.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult UserManagement()
        {
            return View();
        }
    }
}
