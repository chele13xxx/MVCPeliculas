using Microsoft.AspNetCore.Mvc;

namespace MVCPeliculas.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
