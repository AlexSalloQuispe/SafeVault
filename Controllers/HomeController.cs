using Microsoft.AspNetCore.Mvc;

namespace SafeVault.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}